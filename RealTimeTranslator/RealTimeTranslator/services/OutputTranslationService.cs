using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Translation;
using Microsoft.CognitiveServices.Speech;
using NAudio.Wave;
using System.Threading;
using System.IO;

namespace RealTimeTranslator.services;
public class OutputTranslationService
{
    private readonly TokenService _tokenService;
    private bool _isTranslating;
    private System.Timers.Timer _tokenTimer;
    private TranslationRecognizer _translationRecognizer;
    private SpeechSynthesizer _synthesizer;
    public OutputTranslationService(TokenService tokenService)
    {
        _tokenService = tokenService;
    }
    public async Task StartTranslationAsync(string sourceLanguage, string targetLanguage, PushAudioInputStream? pushStream)
    {
        if (_isTranslating)
            return;

        _isTranslating = true;

        using var outputDevice = new WaveOutEvent { DesiredLatency = 60 };

        var authToken = await _tokenService.GetValidTokenAsync();
        var region = _tokenService.Region;

        // Configurar el servicio de traducción de voz
        var speechTranslationConfig = SpeechTranslationConfig.FromAuthorizationToken(
            authToken, 
            region);

        speechTranslationConfig.SpeechRecognitionLanguage = sourceLanguage;
        speechTranslationConfig.AddTargetLanguage(targetLanguage);
        var audioConfig = AudioConfig.FromStreamInput(pushStream);

        var speechConfig = SpeechConfig.FromAuthorizationToken(
            authToken, 
            region);
        speechConfig.SpeechSynthesisVoiceName = "es-MX-JorgeNeural";
        speechConfig.SetSpeechSynthesisOutputFormat(
            SpeechSynthesisOutputFormat.Riff16Khz16BitMonoPcm);   // o 24 kHz


        _translationRecognizer = new TranslationRecognizer(speechTranslationConfig, audioConfig);
        var speakerOut = AudioConfig.FromDefaultSpeakerOutput();
        _synthesizer = new SpeechSynthesizer(speechConfig, speakerOut);

        _translationRecognizer.Recognized += async (s, e) => {
            if (e.Result.Reason == ResultReason.TranslatedSpeech &&
                !string.IsNullOrEmpty(e.Result.Translations[targetLanguage.Split('-')[0]]))
            {
                string translatedText = e.Result.Translations[targetLanguage.Split('-')[0]];

                //string ssml = $@"
                //        <speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='{targetLanguage}'>
                //            <voice name='es-MX-JorgeNeural'>
                //                <prosody rate='1.3'>
                //                    {translatedText}
                //                </prosody>
                //            </voice>
                //        </speak>";


                var result = await _synthesizer.SpeakTextAsync(translatedText);

                if (result.Reason == ResultReason.SynthesizingAudioCompleted)
                {
                    // Guardar audio en un archivo WAV para verificación
                    var filePath = Path.Combine(AppContext.BaseDirectory,
                                               $"tts_{DateTime.Now:yyyyMMddHHmmssfff}.wav");
                    await File.WriteAllBytesAsync(filePath, result.AudioData);
                    Console.WriteLine($"Audio grabado en: {filePath} – bytes: {result.AudioData.Length}");

                    // Convertir el audio sintetizado a un formato reproducible
                    var audioBuffer = new byte[32000]; // Buffer para datos de audio
                    var readBytes = 0;

                    // Crear un MemoryStream para almacenar todo el audio
                    using var memoryStream = new MemoryStream();
                    while ((readBytes = (int)result.AudioData.Length) > 0)
                    {
                        memoryStream.Write(result.AudioData, 0, readBytes);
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
                        await Task.Delay(50);
                    }
                }
            }
        };

        // Configurar temporizador para renovar el token
        _tokenTimer = new System.Timers.Timer(8 * 60 * 1000);
        _tokenTimer.Elapsed += async (s, e) =>
        {
            try
            {
                var newToken = await _tokenService.GetValidTokenAsync();
                _translationRecognizer.AuthorizationToken = newToken;
                _synthesizer.AuthorizationToken = newToken;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.Message.Contains("401"))
                {
                    //AuthenticationRequired?.Invoke(this, EventArgs.Empty);
                }
            }
        };
        _tokenTimer.Start();

        _translationRecognizer.SessionStopped += (s, e) =>
        {
            _isTranslating = false;
        };
        // Iniciar reconocimiento continuo
        await _translationRecognizer.StartContinuousRecognitionAsync();
    }

    public async Task StopTranslationAsync()
    {
        if (!_isTranslating)
            return;

        _tokenTimer?.Stop();
        _tokenTimer?.Dispose();

        if (_translationRecognizer != null)
        {
            await _translationRecognizer.StopContinuousRecognitionAsync();
            _translationRecognizer.Dispose();
            _translationRecognizer = null;
        }

        if (_synthesizer != null)
        {
            _synthesizer.Dispose();
            _synthesizer = null;
        }

        _isTranslating = false;
    }

    public void Dispose()
    {
        StopTranslationAsync().Wait();
        _tokenTimer?.Dispose();
        _translationRecognizer?.Dispose();
        _synthesizer?.Dispose();
    }
}
