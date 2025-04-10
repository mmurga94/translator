namespace RealTimeTranslator;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    // Declaración de controles
    private Button btnLogin;
    private Button btnLogout;
    private Label lblUserInfo;
    
    // Controles para la traducción
    private GroupBox grpAudioConfig;
    private ComboBox cboAudioDevices;
    private Button btnInitAudio;
    private GroupBox grpLanguageConfig;
    private ComboBox cboSourceLanguage;
    private ComboBox cboTargetLanguage;
    private ComboBox cboVoice;
    private Label lblSourceLanguage;
    private Label lblTargetLanguage;
    private Label lblVoice;
    private Button btnStartTranslation;
    private GroupBox grpTranslation;
    private TextBox txtRecognized;
    private TextBox txtTranslated;
    private Label lblRecognized;
    private Label lblTranslated;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;

    // Nuevos controles para la instalación de VB-Cable
    private Panel pnlVBCableInstall;
    private Label lblVBCableMessage;
    private Button btnInstallVBCable;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 700);
        this.Text = "Traductor en Tiempo Real";
        this.Font = new Font("Segoe UI", 9F);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        // Inicialización de btnLogin
        this.btnLogin = new Button();
        this.btnLogin.Text = "Iniciar Sesión";
        this.btnLogin.Location = new Point(12, 12);
        this.btnLogin.Size = new Size(120, 30);
        this.Controls.Add(this.btnLogin);

        // Inicialización de btnLogout
        this.btnLogout = new Button();
        this.btnLogout.Text = "Cerrar Sesión";
        this.btnLogout.Location = new Point(142, 12);
        this.btnLogout.Size = new Size(120, 30);
        this.btnLogout.Enabled = false;
        this.Controls.Add(this.btnLogout);

        // Inicialización de lblUserInfo
        this.lblUserInfo = new Label();
        this.lblUserInfo.Location = new Point(12, 50);
        this.lblUserInfo.Size = new Size(400, 20);
        this.lblUserInfo.Text = "No has iniciado sesión";
        this.Controls.Add(this.lblUserInfo);

        // Panel para la instalación de VB-Cable
        this.pnlVBCableInstall = new Panel();
        this.pnlVBCableInstall.Location = new Point(12, 80);
        this.pnlVBCableInstall.Size = new Size(870, 220);
        this.pnlVBCableInstall.Visible = false;
        this.pnlVBCableInstall.BorderStyle = BorderStyle.FixedSingle;
        this.pnlVBCableInstall.BackColor = Color.FromArgb(248, 249, 250);
        this.Controls.Add(this.pnlVBCableInstall);

        // Mensaje para la instalación de VB-Cable (dividido en dos partes)
        // Título
        Label lblTitle = new Label();
        lblTitle.Text = "🔊 Se requiere instalar VB-Cable";
        lblTitle.Location = new Point(20, 15);
        lblTitle.Size = new Size(830, 25);
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
        this.pnlVBCableInstall.Controls.Add(lblTitle);

        // Instrucciones principales
        this.lblVBCableMessage = new Label();
        this.lblVBCableMessage.Location = new Point(20, 50);
        this.lblVBCableMessage.Size = new Size(830, 70);
        this.lblVBCableMessage.Text = "Para que la aplicación funcione correctamente, es necesario instalar el dispositivo virtual de audio VB-Cable.\r\nPor favor, haz clic en \"Instalar VB-Cable\".";
        this.lblVBCableMessage.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        this.lblVBCableMessage.TextAlign = ContentAlignment.TopCenter;
        this.pnlVBCableInstall.Controls.Add(this.lblVBCableMessage);

        // Instrucciones del instalador
        Label lblInstructions = new Label();
        lblInstructions.Text = "Se abrirá la ventana del instalador. Solo presiona \"Install Driver\", espera a que termine y vuelve al aplicativo.";
        lblInstructions.Location = new Point(20, 125);
        lblInstructions.Size = new Size(830, 20);
        lblInstructions.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblInstructions.TextAlign = ContentAlignment.MiddleCenter;
        lblInstructions.ForeColor = Color.FromArgb(73, 80, 87);
        this.pnlVBCableInstall.Controls.Add(lblInstructions);

        // Botón para instalar VB-Cable
        this.btnInstallVBCable = new Button();
        this.btnInstallVBCable.Text = "Instalar VB-Cable";
        this.btnInstallVBCable.Location = new Point(335, 155);
        this.btnInstallVBCable.Size = new Size(200, 40);
        this.btnInstallVBCable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnInstallVBCable.FlatStyle = FlatStyle.Flat;
        this.btnInstallVBCable.BackColor = Color.FromArgb(13, 110, 253);
        this.btnInstallVBCable.ForeColor = Color.White;
        this.btnInstallVBCable.Cursor = Cursors.Hand;
        this.pnlVBCableInstall.Controls.Add(this.btnInstallVBCable);

        // Agrega un label de agradecimiento
        Label lblThanks = new Label();
        lblThanks.Text = "¡Gracias por tu paciencia!";
        lblThanks.Location = new Point(20, 195);
        lblThanks.Size = new Size(830, 20);
        lblThanks.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblThanks.TextAlign = ContentAlignment.MiddleCenter;
        lblThanks.ForeColor = Color.Gray;
        this.pnlVBCableInstall.Controls.Add(lblThanks);

        // Grupo para configuración de audio
        this.grpAudioConfig = new GroupBox();
        this.grpAudioConfig.Text = "Configuración de Audio";
        this.grpAudioConfig.Location = new Point(12, 80);
        this.grpAudioConfig.Size = new Size(870, 100);
        this.Controls.Add(this.grpAudioConfig);
        
        // ComboBox para dispositivos de audio
        this.cboAudioDevices = new ComboBox();
        this.cboAudioDevices.Location = new Point(20, 30);
        this.cboAudioDevices.Size = new Size(700, 24);
        this.cboAudioDevices.DropDownStyle = ComboBoxStyle.DropDownList;
        this.grpAudioConfig.Controls.Add(this.cboAudioDevices);
        
        // Grupo para configuración de idiomas
        this.grpLanguageConfig = new GroupBox();
        this.grpLanguageConfig.Text = "Configuración de Idiomas";
        this.grpLanguageConfig.Location = new Point(12, 190);
        this.grpLanguageConfig.Size = new Size(870, 120);
        this.Controls.Add(this.grpLanguageConfig);
        
        // Etiqueta para idioma origen
        this.lblSourceLanguage = new Label();
        this.lblSourceLanguage.Text = "Idioma de origen:";
        this.lblSourceLanguage.Location = new Point(20, 30);
        this.lblSourceLanguage.Size = new Size(120, 20);
        this.grpLanguageConfig.Controls.Add(this.lblSourceLanguage);
        
        // ComboBox para idioma origen
        this.cboSourceLanguage = new ComboBox();
        this.cboSourceLanguage.Location = new Point(150, 30);
        this.cboSourceLanguage.Size = new Size(200, 24);
        this.cboSourceLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        this.grpLanguageConfig.Controls.Add(this.cboSourceLanguage);
        
        // Etiqueta para idioma destino
        this.lblTargetLanguage = new Label();
        this.lblTargetLanguage.Text = "Idioma de destino:";
        this.lblTargetLanguage.Location = new Point(370, 30);
        this.lblTargetLanguage.Size = new Size(120, 20);
        this.grpLanguageConfig.Controls.Add(this.lblTargetLanguage);
        
        // ComboBox para idioma destino
        this.cboTargetLanguage = new ComboBox();
        this.cboTargetLanguage.Location = new Point(500, 30);
        this.cboTargetLanguage.Size = new Size(200, 24);
        this.cboTargetLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        this.grpLanguageConfig.Controls.Add(this.cboTargetLanguage);
        
        // Etiqueta para voz
        this.lblVoice = new Label();
        this.lblVoice.Text = "Voz:";
        this.lblVoice.Location = new Point(20, 70);
        this.lblVoice.Size = new Size(120, 20);
        this.grpLanguageConfig.Controls.Add(this.lblVoice);
        
        // ComboBox para voz
        this.cboVoice = new ComboBox();
        this.cboVoice.Location = new Point(150, 70);
        this.cboVoice.Size = new Size(200, 24);
        this.cboVoice.DropDownStyle = ComboBoxStyle.DropDownList;
        this.grpLanguageConfig.Controls.Add(this.cboVoice);
        
        // Botón para iniciar/detener traducción
        this.btnStartTranslation = new Button();
        this.btnStartTranslation.Text = "Iniciar Traducción";
        this.btnStartTranslation.Location = new Point(730, 70);
        this.btnStartTranslation.Size = new Size(120, 30);
        this.btnStartTranslation.Enabled = false;
        this.grpLanguageConfig.Controls.Add(this.btnStartTranslation);

        // Grupo para traducción
        this.grpTranslation = new GroupBox();
        this.grpTranslation.Text = "Traducción en Tiempo Real";
        this.grpTranslation.Location = new Point(12, 320);
        this.grpTranslation.Size = new Size(870, 300);
        this.Controls.Add(this.grpTranslation);
        
        // Etiqueta para texto reconocido
        this.lblRecognized = new Label();
        this.lblRecognized.Text = "Texto reconocido:";
        this.lblRecognized.Location = new Point(20, 30);
        this.lblRecognized.Size = new Size(200, 20);
        this.grpTranslation.Controls.Add(this.lblRecognized);
        
        // TextBox para texto reconocido
        this.txtRecognized = new TextBox();
        this.txtRecognized.Location = new Point(20, 55);
        this.txtRecognized.Size = new Size(830, 100);
        this.txtRecognized.Multiline = true;
        this.txtRecognized.ReadOnly = true;
        this.txtRecognized.ScrollBars = ScrollBars.Vertical;
        this.grpTranslation.Controls.Add(this.txtRecognized);
        
        // Etiqueta para texto traducido
        this.lblTranslated = new Label();
        this.lblTranslated.Text = "Texto traducido:";
        this.lblTranslated.Location = new Point(20, 165);
        this.lblTranslated.Size = new Size(200, 20);
        this.grpTranslation.Controls.Add(this.lblTranslated);
        
        // TextBox para texto traducido
        this.txtTranslated = new TextBox();
        this.txtTranslated.Location = new Point(20, 190);
        this.txtTranslated.Size = new Size(830, 100);
        this.txtTranslated.Multiline = true;
        this.txtTranslated.ReadOnly = true;
        this.txtTranslated.ScrollBars = ScrollBars.Vertical;
        this.grpTranslation.Controls.Add(this.txtTranslated);

        // Barra de estado
        this.statusStrip = new StatusStrip();
        this.statusStrip.Location = new Point(0, 628);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new Size(900, 22);
        this.Controls.Add(this.statusStrip);
        
        // Etiqueta de estado
        this.lblStatus = new ToolStripStatusLabel();
        this.lblStatus.Text = "Listo";
        this.statusStrip.Items.Add(this.lblStatus);
    }

    #endregion
}
