using Microsoft.Identity.Client;
using NAudio.CoreAudioApi;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using System.Linq;

namespace RealTimeTranslator;

public partial class Form1 : Form
{
    private readonly AuthService _authService;
    private readonly AudioService _audioService;
    private readonly TokenService _tokenService;
    private TranslationService _translationService;
    private AuthenticationResult? _authResult;
    private List<MMDevice> _audioDevices;
    private bool _isTranslating = false;

    //private static readonly string FUNCTION_URL = "http://localhost:7143/api/GetSpeechToken";
    private readonly string _functionUrl;

    public Form1(IConfiguration configuration)
    {
        InitializeComponent();
        
        // Obtener URL de la función desde la configuración o usar valor predeterminado
        _functionUrl = configuration["FunctionUrl"] ?? 
            "https://realtimetranslatortokengenerator20250225231552.azurewebsites.net/api/GetSpeechToken";
        
        // Inicializar servicios
        _authService = new AuthService(configuration);
        _audioService = new AudioService();
        _tokenService = new TokenService(_functionUrl);
        
        // Configurar eventos
        ConfigureAuthEvents();
        ConfigureAudioEvents();
        ConfigureTranslationEvents();
        
        // Inicializar opciones de idioma
        InitializeLanguageOptions();
        
        // Configurar estado inicial
        SetInitialState();
        
        // Configurar cierre del formulario
        this.FormClosing += Form1_FormClosing;
    }

    private void SetInitialState()
    {
        // Deshabilitar controles hasta que el usuario inicie sesión
        grpAudioConfig.Enabled = false;
        grpLanguageConfig.Enabled = false;
        grpTranslation.Enabled = false;
    }

    private void ConfigureAuthEvents()
    {
        btnLogin.Click += async (s, e) => await HandleLogin();
        btnLogout.Click += async (s, e) => await HandleLogout();
    }

    private void ConfigureAudioEvents()
    {
        btnInstallVBCable.Click += BtnInstallVBCable_Click;
    }

    private void ConfigureTranslationEvents()
    {
        btnStartTranslation.Click += BtnStartTranslation_Click;
    }

    private void InitializeLanguageOptions()
    {
        // Configurar opciones de idioma de origen
        cboSourceLanguage.Items.Add("Español (es-ES)");
        // Se podrían agregar más idiomas si se desea
        cboSourceLanguage.SelectedIndex = 0;

        // Configurar opciones de idioma de destino
        cboTargetLanguage.Items.Add("Inglés (en)");
        // Se podrían agregar más idiomas si se desea
        cboTargetLanguage.SelectedIndex = 0;

        // Configurar voces
        cboVoice.Items.Add("en-US-GuyNeural");
        cboVoice.Items.Add("en-US-JennyNeural");
        // Se podrían agregar más voces si se desea
        cboVoice.SelectedIndex = 0;
    }

    private async Task HandleLogin()
    {
        try
        {
            _authResult = await _authService.SignInAsync(this);
            var givenName = _authResult.ClaimsPrincipal.Claims.FirstOrDefault(c => c.Type == "given_name")?.Value ?? "";
            var familyName = _authResult.ClaimsPrincipal.Claims.FirstOrDefault(c => c.Type == "family_name")?.Value ?? "";
            lblUserInfo.Text = $"Usuario: {givenName} {familyName}";
            btnLogin.Enabled = false;
            btnLogout.Enabled = true;
            
            // Configurar el token de autenticación para el servicio de tokens
            _tokenService.SetAuthToken(_authResult.AccessToken);
            
            // Habilitar controles después del inicio de sesión
            grpAudioConfig.Enabled = true;
            
            // Cargar dispositivos de audio
            LoadAudioDevices();
            
            UpdateStatus("Inicio de sesión exitoso. Por favor, seleccione un dispositivo de audio virtual.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task HandleReauthentication()
    {
        try
        {
            // Detener la traducción actual
            if (_isTranslating)
            {
                await StopTranslationAsync();
                btnStartTranslation.Text = "Iniciar Traducción";
                _isTranslating = false;
            }
            
            // Notificar al usuario
            MessageBox.Show("Su sesión ha expirado o no está autorizado. Necesita volver a iniciar sesión.", 
                "Reautenticación requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Iniciar proceso de reautenticación
            await HandleLogin();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al reiniciar la sesión: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task HandleLogout()
    {
        try
        {
            // Detener la traducción si está en curso
            if (_isTranslating)
            {
                await StopTranslationAsync();
            }
            
            // Limpiar recursos
            CleanupResources();
            
            // Limpiar el token de autenticación del servicio de tokens
            _tokenService.SetAuthToken(null);
            
            // Cerrar sesión
            await _authService.SignOutAsync();
            _authResult = null;
            lblUserInfo.Text = "No has iniciado sesión";
            btnLogin.Enabled = true;
            btnLogout.Enabled = false;
            
            // Deshabilitar controles
            grpAudioConfig.Enabled = false;
            grpLanguageConfig.Enabled = false;
            grpTranslation.Enabled = false;
            
            // Limpiar cuadros de texto
            txtRecognized.Text = string.Empty;
            txtTranslated.Text = string.Empty;
            
            UpdateStatus("Sesión cerrada correctamente.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cerrar sesión: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadAudioDevices()
    {
        try
        {
            _audioDevices = _audioService.GetAudioOutputDevices();
            cboAudioDevices.Items.Clear();

            // Buscar el dispositivo VB-Cable
            var vbcableDevice = _audioDevices.FirstOrDefault(x => x.FriendlyName.Contains("CABLE Input (VB-Audio Virtual Cable)"));

            if (vbcableDevice == null)
            {
                string rutaInstalador = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VBCABLE_Driver_Pack45", "VBCABLE_Setup_x64.exe");

                if (!File.Exists(rutaInstalador))
                {
                    lblVBCableMessage.Text = "El instalador de VB-Cable no se encontró. Por favor, descárguelo e instálelo manualmente.";
                    btnInstallVBCable.Enabled = false;
                }
                else
                {
                    btnInstallVBCable.Enabled = true;
                }

                // Mostrar solo el panel de instalación y ocultar todo lo demás
                pnlVBCableInstall.Visible = true;
                grpAudioConfig.Visible = false;
                grpLanguageConfig.Visible = false;
                grpTranslation.Visible = false;
                return;
            }

            // Ocultar el panel de instalación y mostrar todo lo demás
            pnlVBCableInstall.Visible = false;
            grpAudioConfig.Visible = true;
            grpLanguageConfig.Visible = true;
            grpTranslation.Visible = true;

            // Agregar todos los dispositivos al ComboBox
            foreach (var device in _audioDevices)
            {
                cboAudioDevices.Items.Add(device.FriendlyName);
            }

            // Seleccionar automáticamente el dispositivo VB-Cable
            if (cboAudioDevices.Items.Count > 0)
            {
                var vbcableIndex = _audioDevices.IndexOf(vbcableDevice);
                if (vbcableIndex >= 0)
                {
                    cboAudioDevices.SelectedIndex = vbcableIndex;
                }
                else
                {
                    cboAudioDevices.SelectedIndex = 0;
                }
            }

            // Deshabilitar el ComboBox por defecto
            cboAudioDevices.Enabled = false;
            
            // Habilitar los controles de traducción
            EnableTranslationControls();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar dispositivos de audio: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task InstalarVBCable(string rutaInstalador)
    {
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = rutaInstalador,
                Arguments = "/S", // Instalación silenciosa
                Verb = "runas",  // Ejecutar como administrador
                UseShellExecute = true
            };

            Process proceso = Process.Start(startInfo);
            await Task.Run(() => proceso.WaitForExit()); // Esperar a que termine de forma asíncrona

            MessageBox.Show("Instalación de VB-Cable completada.", "Éxito", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al ejecutar la instalación: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            throw;
        }
    }

    private void BtnInitAudio_Click(object sender, EventArgs e)
    {
        try
        {
            if (cboAudioDevices.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, seleccione un dispositivo de audio virtual.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedDevice = _audioDevices[cboAudioDevices.SelectedIndex];
            if (_audioService.SetVirtualDevice(selectedDevice) && _audioService.InitializeAudio())
            {
                UpdateStatus("Dispositivo de audio configurado correctamente.");
                btnStartTranslation.Enabled = true;
                grpLanguageConfig.Enabled = true;
                grpTranslation.Enabled = true;
            }
            else
            {
                UpdateStatus("Error al configurar el dispositivo de audio.");
                MessageBox.Show("No se pudo inicializar el dispositivo de audio seleccionado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al inicializar audio: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnStartTranslation_Click(object sender, EventArgs e)
    {
        try
        {
            if (_isTranslating)
            {
                await StopTranslationAsync();
                btnStartTranslation.Text = "Iniciar Traducción";
                _isTranslating = false;
            }
            else
            {
                if (_audioService.GetVirtualAudioOut() == null)
                {
                    MessageBox.Show("Por favor, configure primero el dispositivo de audio.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verificar si el token de autenticación es válido
                if (_authResult == null || string.IsNullOrEmpty(_authResult.AccessToken))
                {
                    MessageBox.Show("La sesión ha expirado. Por favor, inicie sesión nuevamente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    await HandleReauthentication();
                    return;
                }

                // Obtener idiomas seleccionados
                string fromLanguage = "es-ES"; // Por ahora fijo, podría ser dinámico según cboSourceLanguage.SelectedItem
                string toLanguage = "en"; // Por ahora fijo, podría ser dinámico según cboTargetLanguage.SelectedItem
                string voiceName = cboVoice.SelectedItem.ToString();

                UpdateStatus("Iniciando servicio de traducción...");
                
                await StartTranslationAsync(fromLanguage, toLanguage, voiceName);
                btnStartTranslation.Text = "Detener Traducción";
                _isTranslating = true;
            }
        }
        catch (Exception ex)
        {
            UpdateStatus($"Error: {ex.Message}");
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task StartTranslationAsync(string fromLanguage, string toLanguage, string voiceName)
    {
        try
        {
            txtRecognized.Text = "";
            txtTranslated.Text = "";
            
            _translationService = new TranslationService(
                _tokenService,
                _audioService.GetVirtualAudioOut(),
                _audioService.GetBufferedWaveProvider());

            // Configurar eventos del servicio de traducción
            _translationService.RecognizedTextReceived += (sender, text) =>
            {
                this.Invoke(new Action(() => txtRecognized.Text = text));
            };

            _translationService.TranslatedTextReceived += (sender, text) =>
            {
                this.Invoke(new Action(() => txtTranslated.Text = text));
            };

            _translationService.StatusChanged += (sender, status) =>
            {
                this.Invoke(new Action(() => UpdateStatus(status)));
            };
            
            // Configurar el evento de reautenticación
            _translationService.AuthenticationRequired += async (sender, args) =>
            {
                await this.Invoke(async () => await HandleReauthentication());
            };

            await _translationService.StartTranslationAsync(fromLanguage, toLanguage, voiceName);
        }
        catch (Exception ex)
        {
            UpdateStatus($"Error al iniciar la traducción: {ex.Message}");
            
            // Verificar si es un error de autenticación
            if (ex.Message.Contains("401") || ex.Message.ToLower().Contains("authentication"))
            {
                await HandleReauthentication();
            }
            
            throw new Exception($"Error al iniciar la traducción: {ex.Message}", ex);
        }
    }

    private async Task StopTranslationAsync()
    {
        try
        {
            if (_translationService != null)
            {
                UpdateStatus("Deteniendo servicio de traducción...");
                await _translationService.StopTranslationAsync();
                _translationService = null;
            }
        }
        catch (Exception ex)
        {
            UpdateStatus($"Error al detener la traducción: {ex.Message}");
        }
    }

    private void UpdateStatus(string message)
    {
        lblStatus.Text = message;
    }

    private void CleanupResources()
    {
        _translationService?.Dispose();
        _audioService?.Dispose();
    }

    private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        try
        {
            await StopTranslationAsync();
            CleanupResources();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cerrar la aplicación: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnInstallVBCable_Click(object sender, EventArgs e)
    {
        try
        {
            string rutaInstalador = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VBCABLE_Driver_Pack45", "VBCABLE_Setup_x64.exe");
            await InstalarVBCable(rutaInstalador);
            LoadAudioDevices(); // Recargar dispositivos después de la instalación
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error durante la instalación: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EnableTranslationControls()
    {
        grpLanguageConfig.Enabled = true;
        btnStartTranslation.Enabled = true;
    }

    private void DisableTranslationControls()
    {
        grpLanguageConfig.Enabled = false;
        btnStartTranslation.Enabled = false;
    }
}
