using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Translation;
using NAudio.Wave;
using NAudio.CoreAudioApi;
using Microsoft.VisualBasic;
using System.Data;

namespace VBCableTranslator
{
    class Program
    {
        // Configura tu clave y región de Azure
        static string speechKey = "Aj3pALo7YaljHrjk7fhfMZjAL6RnhMbzbA0uJOEQKQP6xyrMkJxkJQQJ99BAACZoyfiXJ3w3AAAYACOGeGM5";
        static string speechRegion = "brazilsouth";
        static ConcurrentQueue<string> translationQueue = new ConcurrentQueue<string>();
        static bool isRunning = true;
        static PushAudioInputStream pushStream;

        static async Task Main(string[] args)
        {
            string sourceLanguage = "en-US";  // Inglés
            string targetLanguage = "es-ES";  // Español

            // Crear un pushStream para enviar audio a Azure
            pushStream = AudioInputStream.CreatePushStream(AudioStreamFormat.GetWaveFormatPCM(16000, 16, 1));

            var cancellationTokenSource = new CancellationTokenSource();
            var translationTask = TranslateAudioAsync(sourceLanguage, targetLanguage, cancellationTokenSource.Token);
            var captureTask = CaptureFromVBCableAsync(cancellationTokenSource.Token);
            var playbackTask = PlayTranslatedAudioAsync(targetLanguage, cancellationTokenSource.Token);

            Console.WriteLine("Traducción en tiempo real iniciada (Inglés → Español)");
            Console.WriteLine("Presiona Enter para detener.");
            Console.ReadLine();

            // Detener todos los procesos
            isRunning = false;
            cancellationTokenSource.Cancel();

            await Task.WhenAll(captureTask, translationTask, playbackTask);
            Console.WriteLine("Traducción detenida. Presiona Enter para salir.");
            Console.ReadLine();
        }

        static async Task CaptureFromVBCableAsync(CancellationToken cancellationToken)
        {
            try
            {
                // Buscar automáticamente VB-Cable entre los dispositivos
                string vbCableName = "CABLE Output"; // Nombre típico de VB-Cable

                using var deviceEnumerator = new MMDeviceEnumerator();
                var captureDevices = deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

                MMDevice vbCableDevice = null;

                foreach (var device in captureDevices)
                {
                    if (device.FriendlyName.Contains(vbCableName))
                    {
                        vbCableDevice = device;
                        break;
                    }
                }

                if (vbCableDevice == null)
                {
                    Console.WriteLine("No se encontró VB-Cable. Utilizando el primer dispositivo disponible.");
                    vbCableDevice = captureDevices[0];
                }

                Console.WriteLine($"Capturando audio desde: {vbCableDevice.FriendlyName}");

                // Usar WasapiCapture para capturar desde VB-Cable
                using var capture = new WasapiCapture(vbCableDevice);

                // Manejar el evento DataAvailable para procesar el audio en tiempo real
                capture.DataAvailable += (s, e) =>
                {
                    if (isRunning && e.BytesRecorded > 0)
                    {
                        try
                        {
                            // Convertir el audio al formato requerido por Azure Speech (16kHz, 16-bit, mono)
                            using var convertedStream = new MemoryStream();
                            using (var resampler = new MediaFoundationResampler(
                                new RawSourceWaveStream(new MemoryStream(e.Buffer, 0, e.BytesRecorded), capture.WaveFormat),
                                new WaveFormat(16000, 16, 1)))
                            {
                                WaveFileWriter.WriteWavFileToStream(convertedStream, resampler);
                                // Omitir los primeros 44 bytes (cabecera WAV)
                                byte[] audioData = convertedStream.ToArray();
                                if (audioData.Length > 44)
                                {
                                    // Enviar directamente al pushStream
                                    pushStream.Write(audioData);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al procesar audio capturado: {ex.Message}");
                        }
                    }
                };

                // Iniciar captura
                capture.StartRecording();
                Console.WriteLine("Captura de audio iniciada...");

                // Mantener la tarea ejecutándose hasta cancelación
                while (isRunning && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(500, cancellationToken);
                }

                // Detener captura limpiamente
                capture.StopRecording();
                Console.WriteLine("Captura de audio detenida.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en la captura de audio: {ex.Message}");
            }
        }

        static async Task TranslateAudioAsync(string sourceLanguage, string targetLanguage, CancellationToken cancellationToken)
        {
            // Configurar el servicio de traducción de voz
            var speechConfig = SpeechTranslationConfig.FromSubscription(speechKey, speechRegion);
            speechConfig.SpeechRecognitionLanguage = sourceLanguage;
            speechConfig.AddTargetLanguage(targetLanguage);

            // Configurar opciones para reconocimiento continuo
            speechConfig.SetProperty(PropertyId.SpeechServiceConnection_InitialSilenceTimeoutMs, "1000");
            speechConfig.SetProperty(PropertyId.Speech_SegmentationSilenceTimeoutMs, "300");

            // Crear configuración de audio desde el pushStream
            var audioConfig = AudioConfig.FromStreamInput(pushStream);

            // Crear el reconocedor de traducción
            using var recognizer = new TranslationRecognizer(speechConfig, audioConfig);

            // Manejar eventos de reconocimiento
            recognizer.Recognized += (s, e) => {
                if (e.Result.Reason == ResultReason.TranslatedSpeech &&
                    !string.IsNullOrEmpty(e.Result.Translations[targetLanguage]))
                {
                    string translatedText = e.Result.Translations[targetLanguage];
                    Console.WriteLine($"Original (EN): {e.Result.Text}");
                    Console.WriteLine($"Traducido (ES): {translatedText}");

                    // Agregar a la cola para reproducción
                    translationQueue.Enqueue(translatedText);
                }
            };

            // Iniciar reconocimiento continuo
            await recognizer.StartContinuousRecognitionAsync();

            try
            {
                // Mantener la tarea ejecutándose hasta cancelación
                while (isRunning && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(500, cancellationToken);
                }
            }
            catch (TaskCanceledException)
            {
                // Ignorar excepción por cancelación
            }
            finally
            {
                // Detener el reconocimiento
                await recognizer.StopContinuousRecognitionAsync();
            }
        }

        static async Task PlayTranslatedAudioAsync(string targetLanguage, CancellationToken cancellationToken)
        {
            // Configurar síntesis de voz
            var speechConfig = SpeechConfig.FromSubscription(speechKey, speechRegion);
            speechConfig.SpeechSynthesisLanguage = targetLanguage;
            speechConfig.SetSpeechSynthesisOutputFormat(SpeechSynthesisOutputFormat.Raw24Khz16BitMonoPcm);

            using var synthesizer = new SpeechSynthesizer(speechConfig);

            // Usar los altavoces predeterminados del sistema para reproducir
            using var outputDevice = new WaveOutEvent { DesiredLatency = 60 }; // Baja latencia

            bool isPlaying = false;

            try
            {
                while (isRunning && !cancellationToken.IsCancellationRequested)
                {
                    // Verificar si hay texto para sintetizar
                    if (!isPlaying && translationQueue.TryDequeue(out string textToSynthesize))
                    {
                        if (!string.IsNullOrEmpty(textToSynthesize))
                        {
                            try
                            {
                                isPlaying = true;

                                // Sintetizar el texto a voz
                                var result = await synthesizer.SpeakTextAsync(textToSynthesize);

                                if (result.Reason == ResultReason.SynthesizingAudioCompleted)
                                {
                                    // Convertir el audio sintetizado a un formato reproducible
                                    using var audioStream = AudioDataStream.FromResult(result);
                                    var audioBuffer = new byte[32000]; // Buffer para datos de audio
                                    var readBytes = 0;

                                    // Crear un MemoryStream para almacenar todo el audio
                                    using var memoryStream = new MemoryStream();
                                    while ((readBytes = (int)audioStream.ReadData(audioBuffer)) > 0)
                                    {
                                        memoryStream.Write(audioBuffer, 0, readBytes);
                                    }

                                    // Rebobinar el stream para lectura
                                    memoryStream.Position = 0;

                                    // Crear un RawSourceWaveStream para reproducir
                                    var waveFormat = new WaveFormat(24000, 16, 1);
                                    var waveStream = new RawSourceWaveStream(memoryStream, waveFormat);

                                    // Inicializar y reproducir el audio
                                    outputDevice.Init(waveStream);
                                    outputDevice.Play();

                                    // Esperar hasta que termine la reproducción
                                    while (outputDevice.PlaybackState == PlaybackState.Playing)
                                    {
                                        await Task.Delay(50, cancellationToken);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error en síntesis: {ex.Message}");
                            }
                            finally
                            {
                                isPlaying = false;
                            }
                        }
                    }
                    else
                    {
                        // Si no hay texto, esperar un poco
                        await Task.Delay(50, cancellationToken);
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // Ignorar excepción por cancelación
            }
        }
    }
}