using Microsoft.CognitiveServices.Speech.Audio;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace RealTimeTranslator.services;
public class OutputAudioService : IDisposable
{
    private PushAudioInputStream? _pushStream;
    private bool _isRunning = true;
    private MMDevice? _virtualDevice;
    private WasapiCapture? _virtualAudioCapture;

    public bool InitializeAudio()
    {
        try
        {
            if (_virtualDevice == null)
                return false;

            // Usar WasapiCapture para capturar desde VB-Cable
            _virtualAudioCapture = new WasapiCapture(_virtualDevice);
            _pushStream = AudioInputStream.CreatePushStream(AudioStreamFormat.GetWaveFormatPCM(16000, 16, 1));

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    public bool SetVirtualDevice(MMDevice device)
    {
        try
        {
            _virtualDevice = device;
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    public void CaptureFromVBCableAsync()
    {
        try
        {
            if( _virtualAudioCapture is null) return;

            // Manejar el evento DataAvailable para procesar el audio en tiempo real
            _virtualAudioCapture.DataAvailable += (s, e) =>
            {
                if (_isRunning && e.BytesRecorded > 0)
                {
                    try
                    {
                        // Convertir el audio al formato requerido por Azure Speech (16kHz, 16-bit, mono)
                        using var convertedStream = new MemoryStream();
                        using var resampler = new MediaFoundationResampler(
                            new RawSourceWaveStream(new MemoryStream(e.Buffer, 0, e.BytesRecorded), _virtualAudioCapture.WaveFormat),
                            new WaveFormat(16000, 16, 1));

                        WaveFileWriter.WriteWavFileToStream(convertedStream, resampler);
                        // Omitir los primeros 44 bytes (cabecera WAV)
                        byte[] audioData = convertedStream.ToArray();
                        if (audioData.Length > 44)
                        {
                            // Enviar directamente al pushStream
                            _pushStream?.Write(audioData);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al procesar audio capturado: {ex.Message}");
                    }
                }
            };

            // Iniciar captura
            _virtualAudioCapture.StartRecording();
            Console.WriteLine("Captura de audio iniciada...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en la captura de audio: {ex.Message}");
        }
    }

    public PushAudioInputStream? GetPushStream()
    {
        return _pushStream;
    }

    public void StopRecording()
    {
        _virtualAudioCapture?.StopRecording();
    }

    public void Dispose()
    {
        _virtualAudioCapture?.StopRecording();
        _virtualAudioCapture?.Dispose();
    }
}
