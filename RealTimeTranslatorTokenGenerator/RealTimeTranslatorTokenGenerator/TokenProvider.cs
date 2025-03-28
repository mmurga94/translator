using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace RealTimeTranslatorTokenGenerator
{
    public class TokenProvider
    {
        private readonly ILogger<TokenProvider> _logger;
        private static readonly HttpClient httpClient = new HttpClient();
        private static string cachedToken = null;
        private static DateTime tokenExpiration = DateTime.MinValue;
        private static readonly object lockObject = new object();

        public TokenProvider(ILogger<TokenProvider> logger)
        {
            _logger = logger;
        }

        [Function("GetSpeechToken")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");
            try
            {
                var token = await GetValidTokenAsync();

                return new OkObjectResult(new
                {
                    token = token,
                    expiresIn = 540, // 9 minutos en segundos
                    region = Environment.GetEnvironmentVariable("AZURE_REGION")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting token: {ex.Message}");
                return new StatusCodeResult(500);
            }
        }

        private async Task<string> GetValidTokenAsync()
        {
            lock (lockObject)
            {
                // Si el token existe y no est� por expirar, retornarlo
                if (!string.IsNullOrEmpty(cachedToken) &&
                    DateTime.UtcNow < tokenExpiration.AddMinutes(-1))
                {
                    return cachedToken;
                }
            }

            // Obtener nuevo token de Azure
            var subscriptionKey = Environment.GetEnvironmentVariable("AZURE_SUBSCRIPTION_KEY");
            var region = Environment.GetEnvironmentVariable("AZURE_REGION");
            var fetchTokenUrl = $"https://{region}.api.cognitive.microsoft.com/sts/v1.0/issueToken";

            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);

            var response = await httpClient.PostAsync(fetchTokenUrl, new StringContent(string.Empty));
            response.EnsureSuccessStatusCode();

            var token = await response.Content.ReadAsStringAsync();

            lock (lockObject)
            {
                cachedToken = token;
                tokenExpiration = DateTime.UtcNow.AddMinutes(9); // Los tokens duran 10 minutos
            }

            return token;
        }
    }
}
