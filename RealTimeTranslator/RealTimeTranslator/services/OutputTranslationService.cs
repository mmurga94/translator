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
        //sourceLanguage = "en-US";  // Inglés
        //targetLanguage = "es-ES";

        var authToken = await _tokenService.GetValidTokenAsync();
        var region = _tokenService.Region;
        // Configurar el servicio de traducción de voz
        var speechTranslationConfig = SpeechTranslationConfig.FromAuthorizationToken(authToken, region);
        speechTranslationConfig.SpeechRecognitionLanguage = sourceLanguage;
        speechTranslationConfig.AddTargetLanguage(targetLanguage);

        var speechConfig = SpeechConfig.FromAuthorizationToken(authToken, region);
        speechConfig.SpeechSynthesisLanguage = targetLanguage;
        speechConfig.SetSpeechSynthesisOutputFormat(SpeechSynthesisOutputFormat.Raw24Khz16BitMonoPcm);

        //Configurar opciones para reconocimiento continuo
        //speechConfig.SetProperty(PropertyId.SpeechServiceConnection_InitialSilenceTimeoutMs, "1000");
        //speechConfig.SetProperty(PropertyId.Speech_SegmentationSilenceTimeoutMs, "300");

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
                Console.WriteLine($"Original (EN): {e.Result.Text}");
                Console.WriteLine($"Traducido (ES): {translatedText}");

                string ssml = $@"
                        <speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='{targetLanguage}'>
                            <voice name='es-MX-JorgeNeural'>
                                <prosody rate='1.3'>
                                    {translatedText}
                                </prosody>
                            </voice>
                        </speak>";

                // Usar SpeakSsmlAsync en lugar de SpeakTextAsync
                await _synthesizer.SpeakSsmlAsync(ssml);
                // Agregar a la cola para reproducción
                //translationQueue.Enqueue(translatedText);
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

    //public async Task PlayTranslatedAudioAsync(string targetLanguage, CancellationToken cancellationToken)
    //{
    //    // Configurar síntesis de voz
    //    var speechConfig = SpeechConfig.FromSubscription(speechKey, speechRegion);
    //    speechConfig.SpeechSynthesisLanguage = targetLanguage;
    //    speechConfig.SetSpeechSynthesisOutputFormat(SpeechSynthesisOutputFormat.Raw24Khz16BitMonoPcm);

    //    using var synthesizer = new SpeechSynthesizer(speechConfig);

    //    bool isPlaying = false;

    //    try
    //    {
    //        while (isRunning && !cancellationToken.IsCancellationRequested)
    //        {
    //            // Verificar si hay texto para sintetizar
    //            if (!isPlaying && translationQueue.TryDequeue(out string textToSynthesize))
    //            {
    //                if (!string.IsNullOrEmpty(textToSynthesize))
    //                {
    //                    try
    //                    {
    //                        isPlaying = true;

    //                        // Crear texto SSML con velocidad aumentada (rate="1.5" es 50% más rápido)
    //                        // Puedes ajustar el valor entre 0.5 (lento) y 3.0 (muy rápido)
    //                        string ssml = $@"
    //                    <speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='{targetLanguage}'>
    //                        <voice name='es-MX-JorgeNeural'>
    //                            <prosody rate='1.3'>
    //                                {textToSynthesize}
    //                            </prosody>
    //                        </voice>
    //                    </speak>";

    //                        // Usar SpeakSsmlAsync en lugar de SpeakTextAsync
    //                        await synthesizer.SpeakSsmlAsync(ssml);
    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        Console.WriteLine($"Error en síntesis: {ex.Message}");
    //                    }
    //                    finally
    //                    {
    //                        isPlaying = false;

    //                        // Agregar una pequeña pausa entre reproducciones
    //                        await Task.Delay(100, cancellationToken);
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                // Si no hay texto, esperar un poco
    //                await Task.Delay(50, cancellationToken);
    //            }
    //        }
    //    }
    //    catch (TaskCanceledException)
    //    {
    //        // Ignorar excepción por cancelación
    //    }
    //}
}
