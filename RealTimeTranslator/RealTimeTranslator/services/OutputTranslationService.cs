using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Translation;
using Microsoft.CognitiveServices.Speech;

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

        var authToken = await _tokenService.GetValidTokenAsync();
        var region = _tokenService.Region;
        // Configurar el servicio de traducción de voz
        var speechTranslationConfig = SpeechTranslationConfig.FromAuthorizationToken(authToken, region);
        speechTranslationConfig.SpeechRecognitionLanguage = sourceLanguage;
        speechTranslationConfig.AddTargetLanguage(targetLanguage);

        var speechConfig = SpeechConfig.FromAuthorizationToken(authToken, region);
        speechConfig.SpeechSynthesisLanguage = targetLanguage;
        speechConfig.SetSpeechSynthesisOutputFormat(SpeechSynthesisOutputFormat.Raw24Khz16BitMonoPcm);

        // Crear configuración de audio desde el pushStream
        var audioConfig = AudioConfig.FromStreamInput(pushStream);

        // Crear el reconocedor de traducción
        _translationRecognizer = new TranslationRecognizer(speechTranslationConfig, audioConfig);
        _synthesizer = new SpeechSynthesizer(speechTranslationConfig);
        // Manejar eventos de reconocimiento
        _translationRecognizer.Recognized += async (s, e) => {
            if (e.Result.Reason == ResultReason.TranslatedSpeech &&
                !string.IsNullOrEmpty(e.Result.Translations[targetLanguage.Split('-')[0]]))
            {
                string translatedText = e.Result.Translations[targetLanguage.Split('-')[0]];

                string ssml = $@"
                        <speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='{targetLanguage}'>
                            <voice name='es-MX-JorgeNeural'>
                                <prosody rate='1.3'>
                                    {translatedText}
                                </prosody>
                            </voice>
                        </speak>";

                await _synthesizer.SpeakSsmlAsync(ssml);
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
