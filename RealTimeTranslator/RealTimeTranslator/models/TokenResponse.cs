namespace RealTimeTranslator.models;

public class TokenResponse
{
    public string token { get; set; }
    public int expiresIn { get; set; }
    public string region { get; set; }
} 