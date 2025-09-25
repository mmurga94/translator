using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Identity.Client;
using POCVoicemeeterConfig;
using RealTimeTranslator.services;

namespace RealTimeTranslator
{
    public partial class TranslatorForm : Form
    {
        private readonly AuthService _authService;
        private readonly InputAudioService _inputAudioService;
        private readonly OutputAudioService _outputAudioService;
        private readonly TokenService _tokenService;
        private InputTranslationService _inputTranslationService;
        private OutputTranslationService _outputTranslationService;
        private AuthenticationResult _authResult;
        private VoicemeeterAPI _voicemeeter;
        private bool _isTranslating = false;

        // Campos para almacenar los códigos de idioma seleccionados
        private string _sourceLanguageCode = "en-US";
        private string _targetLanguageCode = "es-ES";

        public TranslatorForm(
            AuthenticationResult authResult, 
            InputAudioService inputAudioService, 
            OutputAudioService outputAudioService, 
            TokenService tokenService, 
            AuthService authService, 
            VoicemeeterAPI voicemeeterAPI)
        {
            InitializeComponent();
            
            _authResult = authResult;
            _inputAudioService = inputAudioService;
            _outputAudioService = outputAudioService;
            _tokenService = tokenService;
            _authService = authService;
            _voicemeeter = voicemeeterAPI;

            // Configurar el token de autenticación para el servicio de tokens
            _tokenService.SetAuthToken(_authResult.AccessToken);
            
            // Inicializar opciones de idioma y controles
            InitializeLanguageOptions();
            InitializeLanguageUI();
            
            // Mostrar información del usuario
            UpdateUserInfo();
            
            // Configurar eventos
            ConfigureFormEvents();
            Voicemeeter_Init();
        }

        private void UpdateUserInfo()
        {
            var givenName = _authResult.ClaimsPrincipal.Claims.FirstOrDefault(c => c.Type == "given_name")?.Value ?? "";
            var familyName = _authResult.ClaimsPrincipal.Claims.FirstOrDefault(c => c.Type == "family_name")?.Value ?? "";
            lblUserInfo.Text = $"Usuario: {givenName} {familyName}";
            btnLogout.Enabled = true;
        }

        private void ConfigureFormEvents()
        {
            this.FormClosing += TranslatorForm_FormClosing;
            this.btnStartTranslation.Click += BtnStartTranslation_Click;
            this.btnLogout.Click += BtnLogout_Click;
            
            ConfigureLanguageMenuEvents();
        }

        private void InitializeLanguageOptions()
        {
            cboSourceLanguage.Items.Clear();
            cboSourceLanguage.Items.Add("English (en-US)");
            cboSourceLanguage.Items.Add("Español (es-ES)");
            cboSourceLanguage.SelectedIndex = 0;

            cboTargetLanguage.Items.Clear();
            cboTargetLanguage.Items.Add("English (en-US)");
            cboTargetLanguage.Items.Add("Español (es-ES)");
            cboTargetLanguage.SelectedIndex = 1;

            cboVoice.Items.Clear();
            cboVoice.Items.Add("en-US-GuyNeural");
            cboVoice.Items.Add("en-US-JennyNeural");
            cboVoice.Items.Add("es-ES-AlvaroNeural");
            cboVoice.Items.Add("es-ES-ElviraNeural");
            cboVoice.SelectedIndex = 0;
        }

        private void InitializeLanguageUI()
        {
            if (cboSourceLanguage.SelectedItem != null)
            {
                string item = cboSourceLanguage.SelectedItem.ToString();
                lblSourceLanguage.Text = item.Split(' ')[0] + " ▼";
                _sourceLanguageCode = item.Split('(', ')')[1];
            }
            
            if (cboTargetLanguage.SelectedItem != null)
            {
                string item = cboTargetLanguage.SelectedItem.ToString();
                lblTargetLanguage.Text = item.Split(' ')[0] + " ▼";
                _targetLanguageCode = item.Split('(', ')')[1];
            }
        }

        private void ConfigureLanguageMenuEvents()
        {
            if (menuSourceLanguage.Items.Count >= 2 && menuTargetLanguage.Items.Count >= 2)
            {
                ((ToolStripMenuItem)menuSourceLanguage.Items[0]).Click += (s, e) => { SetSourceLanguage("English ▼", "en-US"); };
                ((ToolStripMenuItem)menuSourceLanguage.Items[1]).Click += (s, e) => { SetSourceLanguage("Español ▼", "es-ES"); };
                
                ((ToolStripMenuItem)menuTargetLanguage.Items[0]).Click += (s, e) => { SetTargetLanguage("English ▼", "en-US"); };
                ((ToolStripMenuItem)menuTargetLanguage.Items[1]).Click += (s, e) => { SetTargetLanguage("Español ▼", "es-ES"); };
            }
            
            lblSourceLanguage.Click += (s, e) => { 
                menuSourceLanguage.Show(lblSourceLanguage, new System.Drawing.Point(0, lblSourceLanguage.Height)); 
            };
            
            lblTargetLanguage.Click += (s, e) => { 
                menuTargetLanguage.Show(lblTargetLanguage, new System.Drawing.Point(0, lblTargetLanguage.Height)); 
            };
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
                    if (_inputAudioService.GetVirtualAudioOut() == null)
                    {
                        MessageBox.Show("Por favor, configure primero el dispositivo de audio.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (_authResult == null || string.IsNullOrEmpty(_authResult.AccessToken))
                    {
                        MessageBox.Show("La sesión ha expirado. Por favor, inicie sesión nuevamente.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        await HandleReauthentication();
                        return;
                    }

                    string fromLanguage = _sourceLanguageCode;
                    //string toLanguage = _targetLanguageCode.Split('-')[0];
                    string toLanguage = _targetLanguageCode;

                    string voiceName = SelectVoiceForLanguage(toLanguage);

                    UpdateStatus("Iniciando traducción...");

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
                lblSourceText.Text = ""; 
                lblTargetText.Text = ""; 
                
                _inputTranslationService = new InputTranslationService(
                    _tokenService,
                    _inputAudioService.GetBufferedWaveProvider());

                _outputTranslationService = new OutputTranslationService(_tokenService);

                _inputTranslationService.RecognizedTextReceived += (sender, text) =>
                {
                    this.Invoke(new Action(() => {
                        lblSourceText.Text = text;
                    }));
                };

                _inputTranslationService.TranslatedTextReceived += (sender, text) =>
                {
                    this.Invoke(new Action(() => {
                        lblTargetText.Text = text;
                    }));
                };

                _inputTranslationService.StatusChanged += (sender, status) =>
                {
                    this.Invoke(new Action(() => UpdateStatus(status)));
                };
                
                _inputTranslationService.AuthenticationRequired += async (sender, args) =>
                {
                    await this.Invoke(async () => await HandleReauthentication());
                };

                _outputAudioService.CaptureFromVBCableAsync();
                PushAudioInputStream? pustStream = _outputAudioService.GetPushStream();
                //await Task.WhenAll(
                //     _inputTranslationService.StartTranslationAsync(fromLanguage, toLanguage, voiceName),
                //     _outputTranslationService.StartTranslationAsync(toLanguage, fromLanguage, pustStream)
                //     );
                await _inputTranslationService.StartTranslationAsync(fromLanguage, toLanguage, voiceName);
                await _outputTranslationService.StartTranslationAsync(toLanguage, fromLanguage, pustStream);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error al iniciar traducción: {ex.Message}");
                
                if (ex.Message.Contains("401") || ex.Message.ToLower().Contains("authentication"))
                {
                    await HandleReauthentication();
                }
                
                throw new Exception($"Error al iniciar traducción: {ex.Message}", ex);
            }
        }

        private async Task StopTranslationAsync()
        {
            try
            {
                if (_inputTranslationService != null)
                {
                    UpdateStatus("Deteniendo traducción...");
                    await _inputTranslationService.StopTranslationAsync();
                    _inputTranslationService = null;
                }

                if(_outputTranslationService is not null)
                {
                    await _outputTranslationService.StopTranslationAsync();
                    _outputTranslationService = null;
                }

                _outputAudioService.StopRecording();
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error al detener traducción: {ex.Message}");
            }
        }

        private async Task HandleReauthentication()
        {
            try
            {
                if (_isTranslating)
                {
                    await StopTranslationAsync();
                    btnStartTranslation.Text = "Iniciar Traducción";
                    _isTranslating = false;
                }
                
                MessageBox.Show("Su sesión ha expirado o no está autorizado. Necesita volver a iniciar sesión.", 
                    "Reautenticación requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                var loginForm = new LoginForm(_authService.Configuration); 
                var loginResult = loginForm.ShowDialog();

                if (loginResult == DialogResult.OK)
                {
                    _authResult = loginForm.AuthResult;
                    
                    _tokenService.SetAuthToken(_authResult.AccessToken);
                    
                    UpdateUserInfo();
                    
                    btnStartTranslation.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se pudo re-autenticar. La aplicación se cerrará.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la re-autenticación: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private async void BtnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isTranslating)
                {
                    await StopTranslationAsync();
                }
                
                CleanupResources();
                
                _tokenService.SetAuthToken(null);
                
                await _authService.SignOutAsync();
                
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cerrar sesión: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SelectVoiceForLanguage(string languageCode)
        {
            if (languageCode.StartsWith("es"))
            {
                foreach (var item in cboVoice.Items)
                {
                    if (item.ToString().StartsWith("es-"))
                        return item.ToString();
                }
            }
            else
            {
                foreach (var item in cboVoice.Items)
                {
                    if (item.ToString().StartsWith("en-"))
                        return item.ToString();
                }
            }

            if (cboVoice.SelectedItem != null)
                return cboVoice.SelectedItem.ToString();
            else if (cboVoice.Items.Count > 0)
                return cboVoice.Items[0].ToString();
            else 
                return "";
        }

        private void SetSourceLanguage(string languageName, string languageCode)
        {
            _sourceLanguageCode = languageCode;
            
            lblSourceLanguage.Text = languageName;
            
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

        private void SetTargetLanguage(string languageName, string languageCode)
        {
            _targetLanguageCode = languageCode;
            
            lblTargetLanguage.Text = languageName;
            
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

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void CleanupResources()
        {
            _inputTranslationService?.Dispose();
        }

        private async void TranslatorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                await StopTranslationAsync();
                _outputAudioService.StopRecording();
                CleanupResources();
                _voicemeeter.Logout();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cerrar la aplicación: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Voicemeeter_Init()
        {
            _voicemeeter.RunVoicemeeter(VoicemeeterAPI.VOICEMEETER_BANANA);
            _voicemeeter.Login();

            _voicemeeter.ConnectVirtualInputToOutput(3, 0, false);
            _voicemeeter.ConnectVirtualInputToOutput(3, 1, false);
            _voicemeeter.ConnectVirtualInputToOutput(3, 2, false);
            _voicemeeter.ConnectVirtualInputToOutput(3, 4, false);

            _voicemeeter.ConnectVirtualInputToOutput(4, 0, false);
            _voicemeeter.ConnectVirtualInputToOutput(4, 1, false);
            _voicemeeter.ConnectVirtualInputToOutput(4, 2, false);
            _voicemeeter.ConnectVirtualInputToOutput(4, 3, false);

            _voicemeeter.ConnectVirtualInputToOutput(3, 3, true);
            _voicemeeter.ConnectVirtualInputToOutput(4, 4, true);
        }
    }
} 