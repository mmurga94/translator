using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace RealTimeTranslator.services;

public class InputAudioService : IDisposable
{
    private WasapiOut _virtualAudioOut;
    private BufferedWaveProvider _bufferedWaveProvider;
    private MMDevice _virtualDevice;

    public List<MMDevice> GetAudioOutputDevices()
    {
        var enumerator = new MMDeviceEnumerator();
        return enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).ToList();
    }

    public List<MMDevice> GetAudioInputDevices()
    {
        using var deviceEnumerator = new MMDeviceEnumerator();
        return deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active).ToList();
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

    public bool InitializeAudio()
    {
        try
        {
            if (_virtualDevice == null)
                return false;

            _virtualAudioOut = new WasapiOut(_virtualDevice, AudioClientShareMode.Shared, true, 100);
            _bufferedWaveProvider = new BufferedWaveProvider(new WaveFormat(16000, 16, 1));
            _bufferedWaveProvider.BufferLength = 16000 * 2 * 30;
            _virtualAudioOut.Init(_bufferedWaveProvider);
            _virtualAudioOut.Play();

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public WasapiOut GetVirtualAudioOut()
    {
        return _virtualAudioOut;
    }

    public BufferedWaveProvider GetBufferedWaveProvider()
    {
        return _bufferedWaveProvider;
    }

    public void Dispose()
    {
        if (_virtualAudioOut != null)
        {
            _virtualAudioOut.Stop();
            _virtualAudioOut.Dispose();
            _virtualAudioOut = null;
        }
    }
} 