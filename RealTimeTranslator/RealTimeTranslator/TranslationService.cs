using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Translation;
using NAudio.Wave;
using System;
using System.Threading.Tasks;

namespace RealTimeTranslator;

public class TranslationService : IDisposable
{
    private readonly TokenService _tokenService;
    private TranslationRecognizer _translationRecognizer;
    private SpeechSynthesizer _synthesizer;
    private bool _isTranslating;
    private readonly BufferedWaveProvider _bufferedWaveProvider;
    private readonly WasapiOut _virtualAudioOut;
    private System.Timers.Timer _tokenTimer;
    private static readonly object _consoleLock = new object();

    public event EventHandler<string> RecognizedTextReceived;
    public event EventHandler<string> TranslatedTextReceived;
    public event EventHandler<string> StatusChanged;
    public event EventHandler AuthenticationRequired;

    public TranslationService(TokenService tokenService, WasapiOut virtualAudioOut, BufferedWaveProvider bufferedWaveProvider)
    {
        _tokenService = tokenService;
        _virtualAudioOut = virtualAudioOut;
        _bufferedWaveProvider = bufferedWaveProvider;
        _isTranslating = false;
    }

    public async Task StartTranslationAsync(string fromLanguage, string toLanguage, string voiceName)
    {
        if (_isTranslating)
            return;

        try
        {
            _isTranslating = true;

            var authToken = await _tokenService.GetValidTokenAsync();
            var region = _tokenService.Region;

            // Configurar la traducción
            var speechTranslationConfig = SpeechTranslationConfig.FromAuthorizationToken(
                authToken,
                region);

            speechTranslationConfig.SpeechRecognitionLanguage = fromLanguage;
            speechTranslationConfig.AddTargetLanguage(toLanguage);

            // Configurar la síntesis de voz
            var speechConfig = SpeechConfig.FromAuthorizationToken(
                authToken,
                region);
            speechConfig.SpeechSynthesisVoiceName = voiceName;

            // Configurar el stream de audio personalizado
            var streamConfig = AudioOutputStream.CreatePullStream();
            var audioConfig = AudioConfig.FromStreamOutput(streamConfig);

            _synthesizer = new SpeechSynthesizer(speechConfig, audioConfig);
            _translationRecognizer = new TranslationRecognizer(speechTranslationConfig);

            // Eventos de reconocimiento
            _translationRecognizer.Recognized += async (s, e) =>
            {
                if (e.Result.Reason == ResultReason.TranslatedSpeech)
                {
                    RecognizedTextReceived?.Invoke(this, e.Result.Text);
                    TranslatedTextReceived?.Invoke(this, e.Result.Translations[toLanguage]);

                    var result = await _synthesizer.SpeakTextAsync(e.Result.Translations[toLanguage]);

                    if (result.AudioData != null && result.AudioData.Length > 0)
                    {
                        _bufferedWaveProvider.AddSamples(result.AudioData, 0, result.AudioData.Length);
                    }
                }
            };

            _translationRecognizer.Canceled += (s, e) =>
            {
                if (e.Reason == CancellationReason.Error)
                {
                    if (e.ErrorCode == CancellationErrorCode.ConnectionFailure || 
                        e.ErrorCode == CancellationErrorCode.AuthenticationFailure)
                    {
                        // Notificar que se requiere reautenticación
                        StatusChanged?.Invoke(this, "Error de autenticación. Se requiere volver a iniciar sesión.");
                        AuthenticationRequired?.Invoke(this, EventArgs.Empty);
                    }
                    
                    StatusChanged?.Invoke(this, $"Error: {e.ErrorCode} - {e.ErrorDetails}");
                }
                _isTranslating = false;
            };

            _translationRecognizer.SessionStarted += (s, e) =>
            {
                StatusChanged?.Invoke(this, "Sesión de traducción iniciada");
            };

            _translationRecognizer.SessionStopped += (s, e) =>
            {
                StatusChanged?.Invoke(this, "Sesión de traducción detenida");
                _isTranslating = false;
            };

            // Iniciar la traducción continua
            await _translationRecognizer.StartContinuousRecognitionAsync();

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
                    // Si hay un error al renovar el token, podría ser un problema de autenticación
                    StatusChanged?.Invoke(this, $"Error renovando el token: {ex.Message}");
                    if (ex.InnerException != null && ex.InnerException.Message.Contains("401"))
                    {
                        AuthenticationRequired?.Invoke(this, EventArgs.Empty);
                    }
                }
            };
            _tokenTimer.Start();

            StatusChanged?.Invoke(this, "Traducción iniciada. Comienza a hablar.");
        }
        catch (Exception ex)
        {
            _isTranslating = false;
            StatusChanged?.Invoke(this, $"Error al iniciar la traducción: {ex.Message}");
            
            // Verificar si es un error de autenticación
            if (ex.Message.Contains("401") || ex.Message.Contains("autenticación") || ex.Message.Contains("autorización"))
            {
                AuthenticationRequired?.Invoke(this, EventArgs.Empty);
            }
            
            throw;
        }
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
        StatusChanged?.Invoke(this, "Traducción detenida");
    }

    public void Dispose()
    {
        StopTranslationAsync().Wait();
        _tokenTimer?.Dispose();
        _translationRecognizer?.Dispose();
        _synthesizer?.Dispose();
    }
} 