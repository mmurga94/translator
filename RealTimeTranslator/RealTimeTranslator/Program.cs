using Microsoft.Extensions.Configuration;
using RealTimeTranslator.services;
using System;
using System.IO;
using System.Windows.Forms;

namespace RealTimeTranslator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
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
                // Servicios compartidos
                InputAudioService inputAudioService = new ();
                OutputAudioService outputAudioService = new ();
                var tokenService = new TokenService(configuration["FunctionUrl"] ?? 
                    "https://realtimetranslatortokengenerator20250225231552.azurewebsites.net/api/GetSpeechToken");
                var authService = new AuthService(configuration);

                // Verificar la instalación de VB-Cable
                var vbCableForm = new VBCableSetupForm(inputAudioService, outputAudioService);
                result = vbCableForm.DialogResult;

                while(result == DialogResult.No)
                {
                    result = vbCableForm.ShowDialog();
                }

                if (result == DialogResult.OK)
                {
                    // Crear el formulario de traducción principal
                    var translatorForm = new TranslatorForm(loginForm.AuthResult, inputAudioService, outputAudioService, tokenService, authService);
                    
                    // Ejecutar la aplicación con TranslatorForm como formulario principal
                    Application.Run(translatorForm);
                    
                    // El código aquí se ejecutará después de que TranslatorForm se cierre
                }

                // Limpiar recursos de servicios compartidos al salir de la aplicación
                inputAudioService.Dispose();
                outputAudioService.Dispose();
            }
        }
    }
}