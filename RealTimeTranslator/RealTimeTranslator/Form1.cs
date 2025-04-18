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

    // Campos para almacenar los códigos de idioma seleccionados
    private string _sourceLanguageCode = "en-US";
    private string _targetLanguageCode = "es-ES";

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
        grpLanguageConfig.Enabled = false;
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
        cboSourceLanguage.Items.Clear();
        cboSourceLanguage.Items.Add("English (en-US)");
        cboSourceLanguage.Items.Add("Español (es-ES)");
        cboSourceLanguage.SelectedIndex = 0;

        // Configurar opciones de idioma de destino
        cboTargetLanguage.Items.Clear();
        cboTargetLanguage.Items.Add("English (en)");
        cboTargetLanguage.Items.Add("Español (es-ES)");
        cboTargetLanguage.SelectedIndex = 1;

        // Configurar voces
        cboVoice.Items.Clear();
        cboVoice.Items.Add("en-US-GuyNeural");
        cboVoice.Items.Add("en-US-JennyNeural");
        cboVoice.Items.Add("es-ES-AlvaroNeural");
        cboVoice.Items.Add("es-ES-ElviraNeural");
        cboVoice.SelectedIndex = 0;
        
        // Conectar eventos para actualizar controles de la nueva interfaz
        cboSourceLanguage.SelectedIndexChanged += (s, e) => {
            if (cboSourceLanguage.SelectedItem != null)
            {
                string item = cboSourceLanguage.SelectedItem.ToString();
                string name = item.Split(' ')[0];
                string code = item.Split('(', ')')[1];
                lblSourceLanguage.Text = name + " ▼";
                _sourceLanguageCode = code;
            }
        };
        
        cboTargetLanguage.SelectedIndexChanged += (s, e) => {
            if (cboTargetLanguage.SelectedItem != null)
            {
                string item = cboTargetLanguage.SelectedItem.ToString();
                string name = item.Split(' ')[0];
                string code = item.Split('(', ')')[1];
                lblTargetLanguage.Text = name + " ▼";
                _targetLanguageCode = code;
            }
        };
        
        // Inicializar las etiquetas de idioma
        if (cboSourceLanguage.SelectedItem != null)
        {
            string item = cboSourceLanguage.SelectedItem.ToString();
            lblSourceLanguage.Text = item.Split(' ')[0] + "  ▼";
        }
        
        if (cboTargetLanguage.SelectedItem != null)
        {
            string item = cboTargetLanguage.SelectedItem.ToString();
            lblTargetLanguage.Text = item.Split(' ')[0] + "  ▼";
        }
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
            
            // Mostrar la pantalla de traducción
            pnlWelcome.Visible = false;
            pnlTranslation.Visible = true;
            
            // Cargar dispositivos de audio y verificar VB-Cable
            LoadAudioDevices();
            
            // Inicializar los textos de ejemplo si VB-Cable está instalado
            if (!pnlVBCableInstall.Visible)
            {
                // Ejemplo solo si no hay texto actual
                if (string.IsNullOrEmpty(lblSourceText.Text))
                {
                    if (_sourceLanguageCode.StartsWith("en"))
                    {
                        lblSourceText.Text = "Hello, how are you?";
                        lblTargetText.Text = "Hola, ¿cómo estás?";
                    }
                    else
                    {
                        lblSourceText.Text = "Hola, ¿cómo estás?";
                        lblTargetText.Text = "Hello, how are you?";
                    }
                }
            }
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
                btnStartTranslation.Text = "Start translation";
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
            grpLanguageConfig.Enabled = false;
            
            // Volver a la pantalla de bienvenida
            pnlTranslation.Visible = false;
            pnlWelcome.Visible = true;
            
            // Restaurar texto de ejemplo
            lblSourceText.Text = "";
            lblTargetText.Text = "";
            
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
                    lblVBCableMessage.Text = "🔊 Se requiere instalar VB-Cable\n\nPara que la aplicación funcione correctamente\nes necesario instalar el dispositivo VB-Cable.\n\nPor favor, haz clic en el botón de abajo.\n\nSe abrirá el instalador, solo presiona\n\"Install Driver\" y espera a que termine.";
                    btnInstallVBCable.Enabled = true;
                }

                // Mostrar el panel de instalación y ocultar elementos de traducción
                ShowInstallationPanel();
                return;
            }

            // VB-Cable encontrado, configurar y mostrar elementos de traducción
            _audioService.SetVirtualDevice(vbcableDevice);
            _audioService.InitializeAudio();
            
            // Ocultar el panel de instalación y mostrar los elementos de traducción
            HideInstallationPanel();
            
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
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al ejecutar la instalación: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            throw;
        }
    }

    private async void BtnStartTranslation_Click(object sender, EventArgs e)
    {
        try
        {
            if (_isTranslating)
            {
                await StopTranslationAsync();
                btnStartTranslation.Text = "Start translation";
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

                // Usar los idiomas seleccionados
                string fromLanguage = _sourceLanguageCode;
                string toLanguage = _targetLanguageCode.Split('-')[0]; // Solo necesitamos el código del idioma, no la región

                // Seleccionar voz apropiada según el idioma de destino
                string voiceName = SelectVoiceForLanguage(toLanguage);

                UpdateStatus("Iniciando servicio de traducción...");
                
                await StartTranslationAsync(fromLanguage, toLanguage, voiceName);
                btnStartTranslation.Text = "Stop translation";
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
            lblSourceText.Text = ""; // Limpiar también la etiqueta en la nueva interfaz
            lblTargetText.Text = ""; // Limpiar también la etiqueta en la nueva interfaz
            
            _translationService = new TranslationService(
                _tokenService,
                _audioService.GetBufferedWaveProvider());

            // Configurar eventos del servicio de traducción
            _translationService.RecognizedTextReceived += (sender, text) =>
            {
                this.Invoke(new Action(() => {
                    lblSourceText.Text = text; // Actualizar también la etiqueta en la nueva interfaz
                }));
            };

            _translationService.TranslatedTextReceived += (sender, text) =>
            {
                this.Invoke(new Action(() => {
                    lblTargetText.Text = text; // Actualizar también la etiqueta en la nueva interfaz
                }));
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
            // Actualizar mensaje para indicar que se está instalando
            lblVBCableMessage.Text = "Instalando VB-Cable, espere por favor...";
            btnInstallVBCable.Enabled = false;
            
            string rutaInstalador = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VBCABLE_Driver_Pack45", "VBCABLE_Setup_x64.exe");
            await InstalarVBCable(rutaInstalador);
            
            // Mensaje de éxito
            lblVBCableMessage.Text = "VB-Cable instalado correctamente. Recargando dispositivos...";
            
            // Dar tiempo para que el sistema reconozca el nuevo dispositivo
            await Task.Delay(2000);
            
            // Recargar dispositivos después de la instalación
            LoadAudioDevices();
            
            // Si se ha detectado el dispositivo, mostrar mensaje de éxito
            if (pnlVBCableInstall.Visible == false)
            {
                MessageBox.Show("VB-Cable se ha instalado correctamente y está listo para usarse.", 
                    "Instalación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Si todavía no se detecta, puede ser necesario reiniciar
                lblVBCableMessage.Text = "VB-Cable instalado, pero no se detecta. Puede ser necesario reiniciar el equipo.";
                btnInstallVBCable.Text = "Reintentar";
                btnInstallVBCable.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            lblVBCableMessage.Text = "Error durante la instalación. Intente nuevamente.";
            btnInstallVBCable.Enabled = true;
            
            MessageBox.Show($"Error durante la instalación: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EnableTranslationControls()
    {
        grpLanguageConfig.Enabled = true;
        btnStartTranslation.Enabled = true;
    }

    // Método para seleccionar la voz apropiada según el idioma
    private string SelectVoiceForLanguage(string languageCode)
    {
        if (languageCode.StartsWith("es"))
        {
            // Para español, buscar una voz en español
            foreach (var item in cboVoice.Items)
            {
                if (item.ToString().StartsWith("es-"))
                    return item.ToString();
            }
        }
        else
        {
            // Para inglés o cualquier otro idioma, buscar una voz en inglés
            foreach (var item in cboVoice.Items)
            {
                if (item.ToString().StartsWith("en-"))
                    return item.ToString();
            }
        }

        // Si no se encuentra una voz específica, usar la seleccionada actualmente
        return cboVoice.SelectedItem.ToString();
    }

    // Método para establecer el idioma origen
    private void SetSourceLanguage(string languageName, string languageCode)
    {   
        // Guardar el código de idioma
        _sourceLanguageCode = languageCode;
        
        // Seleccionar el idioma correspondiente en el ComboBox oculto
        for (int i = 0; i < cboSourceLanguage.Items.Count; i++)
        {
            string item = cboSourceLanguage.Items[i].ToString();
            if (item.Contains(languageCode))
            {
                cboSourceLanguage.SelectedIndex = i;
                break;
            }
        }
    }

    // Método para establecer el idioma destino
    private void SetTargetLanguage(string languageName, string languageCode)
    {      
        // Guardar el código de idioma
        _targetLanguageCode = languageCode;
        
        // Seleccionar el idioma correspondiente en el ComboBox oculto
        for (int i = 0; i < cboTargetLanguage.Items.Count; i++)
        {
            string item = cboTargetLanguage.Items[i].ToString();
            if (item.Contains(languageCode))
            {
                cboTargetLanguage.SelectedIndex = i;
                break;
            }
        }
    }

    // Método para mostrar el panel de instalación y ocultar elementos de traducción
    private void ShowInstallationPanel()
    {
        // Mostrar el panel de instalación
        pnlVBCableInstall.Visible = true;
        
        // Ocultar elementos de traducción
        pnlSourceText.Visible = false;
        pnlTargetText.Visible = false;
        btnStartTranslation.Visible = false;
        
        // Ocultar elementos relacionados con la selección de idiomas
        pnlLanguageSelector.Visible = false;
        lblSelectLanguages.Visible = false;
        
        // Deshabilitar configuración de idiomas
        grpLanguageConfig.Enabled = false;
    }

    // Método para ocultar el panel de instalación y mostrar elementos de traducción
    private void HideInstallationPanel()
    {
        // Ocultar el panel de instalación
        pnlVBCableInstall.Visible = false;
        
        // Mostrar elementos de traducción
        pnlSourceText.Visible = true;
        pnlTargetText.Visible = true;
        btnStartTranslation.Visible = true;
        
        // Mostrar elementos relacionados con la selección de idiomas
        pnlLanguageSelector.Visible = true;
        lblSelectLanguages.Visible = true;
    }
}
