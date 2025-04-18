using Microsoft.Identity.Client;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace RealTimeTranslator.services;

public class AuthService
{
    private readonly IPublicClientApplication _clientApp;
    private readonly string _clientId;
    private readonly string _authority;
    private readonly IConfiguration _configuration;
    
    // Añadir el scope específico para el Azure Function
    private readonly string[] _scopes;

    // Propiedad pública para acceder a la configuración
    public IConfiguration Configuration => _configuration;

    public AuthService(IConfiguration configuration)
    {
        _configuration = configuration;
        
        // Cargar configuración desde appsettings.json
        _clientId = configuration["AzureB2C:ClientId"];
        var tenantName = configuration["AzureB2C:TenantName"];
        var signUpSignInPolicyId = configuration["AzureB2C:SignUpSignInPolicyId"];
        _authority = $"https://{tenantName}.b2clogin.com/tfp/{tenantName}.onmicrosoft.com/{signUpSignInPolicyId}";
        
        _scopes = new string[] { 
            "openid", 
            "profile",
            configuration["AzureB2C:ApiScope"]
        };

        _clientApp = PublicClientApplicationBuilder
            .Create(_clientId)
            .WithAuthority(_authority)
            .WithRedirectUri("http://localhost")
            .Build();
    }

    public async Task<AuthenticationResult> SignInAsync(IWin32Window parentWindow)
    {
        try
        {
            // Intenta obtener un token silenciosamente primero
            IEnumerable<IAccount> accounts = await _clientApp.GetAccountsAsync();
            if (accounts.Any())
            {
                return await _clientApp.AcquireTokenSilent(_scopes, accounts.FirstOrDefault())
                    .ExecuteAsync();
            }

            // Si no hay token en caché, muestra el diálogo de inicio de sesión
            return await _clientApp.AcquireTokenInteractive(_scopes)
                .WithParentActivityOrWindow(parentWindow)
                .WithPrompt(Prompt.SelectAccount) // Permite al usuario seleccionar entre cuentas disponibles
                .ExecuteAsync();
        }
        catch (MsalException ex)
        {
            MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            throw;
        }
    }

    public async Task SignOutAsync()
    {
        var accounts = await _clientApp.GetAccountsAsync();
        foreach (var account in accounts)
        {
            await _clientApp.RemoveAsync(account);
        }
    }
} 