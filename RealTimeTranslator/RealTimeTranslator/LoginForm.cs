using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using RealTimeTranslator.services;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealTimeTranslator
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        private AuthenticationResult _authResult;
        private readonly IConfiguration _configuration;

        public AuthenticationResult AuthResult => _authResult;

        public LoginForm(IConfiguration configuration)
        {
            InitializeComponent();
            _configuration = configuration;
            _authService = new AuthService(configuration);
            
            // Asignar el evento Click aquí
            this.btnLogin.Click += BtnLogin_Click;
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                _authResult = await _authService.SignInAsync(this);
                DialogResult = DialogResult.OK;
                this.Close(); // Cerrar el formulario después del éxito
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                this.Close(); // Cerrar el formulario después del error
            }
        }

        // Las declaraciones de controles ahora están en el archivo .Designer.cs
        // El método Dispose ahora está en el archivo .Designer.cs
    }
} 