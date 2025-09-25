using NAudio.CoreAudioApi;
using RealTimeTranslator.services;
using System.Diagnostics;


namespace RealTimeTranslator
{
    public partial class VirtualDeviceSetupForm : Form
    {
        private readonly InputAudioService _inputAudioService;
        private readonly OutputAudioService _outputAudioService;
        private MMDevice _inputVbcableDevice;
        private MMDevice _outputVbcableDevice;

        public VirtualDeviceSetupForm(InputAudioService audioService, OutputAudioService outputAudioService)
        {
            InitializeComponent();
            _inputAudioService = audioService;
            _outputAudioService = outputAudioService;
            
            // Asignar evento click
            this.btnInstallVBCable.Click += BtnInstallVBCable_Click;
            
            // Comprobar instalación inicial
            CheckVBCableInstallation();
        }

        private void CheckVBCableInstallation()
        {
            try
            {
                var audioDevices = _inputAudioService.GetAudioOutputDevices();
                _inputVbcableDevice = audioDevices.FirstOrDefault(x => x.FriendlyName.Contains("Voicemeeter Input (VB-Audio Voicemeeter VAIO)"));
                var oAudioDevices = _inputAudioService.GetAudioInputDevices();
                _outputVbcableDevice = oAudioDevices.FirstOrDefault(x => x.FriendlyName.Contains("Voicemeeter Out B2 (VB-Audio Voicemeeter VAIO)"));

                if (_inputVbcableDevice is not null && _outputVbcableDevice is not null)
                {
                    _inputAudioService.SetVirtualDevice(_inputVbcableDevice);
                    _outputAudioService.SetVirtualDevice(_outputVbcableDevice);
                    _inputAudioService.InitializeAudio();
                    _outputAudioService.InitializeAudio();
                    DialogResult = DialogResult.OK;
                    return;
                }

                string rutaInstalador = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VoicemeeterSetup_v2119", "voicemeeterprosetup.exe");
                if (!File.Exists(rutaInstalador))
                {
                    lblVBCableMessage.Text = "El instalador de Voicemeeter no se encontró.\nPor favor, descárguelo e instálelo manualmente.";
                    btnInstallVBCable.Enabled = false;
                }
                else
                {
                    // Establecer el texto aquí ya que el control se crea en el Designer
                    lblVBCableMessage.Text = "🔊 Se requiere instalar el dispositivo virtual Voicemeeter\n\nPara que la aplicación funcione correctamente\nes necesario instalar el dispositivo Voicemeeter.\n\nPor favor, haz clic en el botón de abajo.\n\nSe abrirá el instalador, solo presiona\n\"Install Driver\" y espera a que termine.";
                }
                DialogResult = DialogResult.No;
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar Voicemeeter: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnInstallVBCable_Click(object sender, EventArgs e)
        {
            try
            {
                lblVBCableMessage.Text = "Instalando Voicemeeter, espere por favor...";
                btnInstallVBCable.Enabled = false;
                
                string rutaInstalador = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VoicemeeterSetup_v2119", "voicemeeterprosetup.exe");
                await InstalarVBCable(rutaInstalador);
                
                lblVBCableMessage.Text = "Voicemeeter instalado correctamente. Verificando...";
                await Task.Delay(3000); // Aumentar espera por si acaso
                
                CheckVBCableInstallation(); // Re-verificar después de instalar
                
                if (_inputVbcableDevice == null) // Si aún es null después de verificar
                {
                   lblVBCableMessage.Text = "Voicemeeter instalado, pero no se detecta.\nPuede ser necesario reiniciar el equipo.";
                   btnInstallVBCable.Text = "Reintentar Verificación";
                   btnInstallVBCable.Enabled = true;
                   // No cerramos, dejamos que el usuario reintente o cierre manualmente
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

                using (Process proceso = Process.Start(startInfo))
                {
                    if (proceso != null)
                    {
                       await proceso.WaitForExitAsync(); // Usar versión asíncrona
                    }
                    else
                    {
                       throw new Exception("No se pudo iniciar el proceso de instalación.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Proporcionar más detalles si es posible
                MessageBox.Show($"Error al ejecutar la instalación: {ex.Message}\nAsegúrese de tener permisos de administrador.", "Error de Instalación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // Re-lanzar para que el llamador sepa que falló
            }
        }
    }
} 