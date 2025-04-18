using RealTimeTranslator.models;
using System.Text.Json;

namespace RealTimeTranslator.services;

public class TokenService
{
    private readonly HttpClient _httpClient;
    private string _token;
    private DateTime _tokenExpiration;
    private readonly string _functionUrl;
    private string _region;
    private string _authToken;

    public TokenService(string functionUrl)
    {
        _httpClient = new HttpClient();
        _functionUrl = functionUrl;
    }

    public void SetAuthToken(string authToken)
    {
        _authToken = authToken;
    }

    public async Task<string> GetValidTokenAsync()
    {
        if (string.IsNullOrEmpty(_token) || DateTime.UtcNow >= _tokenExpiration.AddMinutes(-1))
        {
            await RefreshTokenAsync();
        }
        return _token;
    }

    public string Region => _region;

    private async Task RefreshTokenAsync()
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Clear();

            // Añadir el token de autenticación si está disponible
            if (!string.IsNullOrEmpty(_authToken))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_authToken}");
            }

            var response = await _httpClient.GetAsync(_functionUrl);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(content);

            if (tokenResponse != null)
            {
                _token = tokenResponse.token;
                _tokenExpiration = DateTime.UtcNow.AddSeconds(tokenResponse.expiresIn);
                _region = tokenResponse.region;
            }
            else
            {
                throw new Exception("No se pudo deserializar la respuesta del token");
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar el token", ex);
        }
    }
} 