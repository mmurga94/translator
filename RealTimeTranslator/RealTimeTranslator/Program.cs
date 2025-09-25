using Microsoft.Extensions.Configuration;
using POCVoicemeeterConfig;
using RealTimeTranslator.services;

namespace RealTimeTranslator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cargar configuración
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            // Iniciar con el formulario de login
            RunApplication(configuration);
        }

        private static void RunApplication(IConfiguration configuration)
        {
            // Crear formulario de login
            var loginForm = new LoginForm(configuration);
            var result = loginForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                InputAudioService inputAudioService = new ();
                OutputAudioService outputAudioService = new ();
                VoicemeeterAPI voicemeeterAPI = new ();

                var tokenService = new TokenService(configuration["FunctionUrl"] ?? 
                    "https://realtimetranslatortokengenerator20250225231552.azurewebsites.net/api/GetSpeechToken");
                var authService = new AuthService(configuration);

                var virtualDeviceForm = new VirtualDeviceSetupForm(inputAudioService, outputAudioService);
                result = virtualDeviceForm.DialogResult;

                while(result == DialogResult.No)
                {
                    result = virtualDeviceForm.ShowDialog();
                }

                if (result == DialogResult.OK)
                {
                    var translatorForm = new TranslatorForm(loginForm.AuthResult, inputAudioService, outputAudioService, tokenService, authService, voicemeeterAPI);
                    
                    Application.Run(translatorForm);
                }

                inputAudioService.Dispose();
                outputAudioService.Dispose();
                voicemeeterAPI.Logout();
            }
        }
    }
}