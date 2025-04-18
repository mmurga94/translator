namespace RealTimeTranslator;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    // Controles para la bienvenida
    private Panel pnlWelcome;
    private Label lblWelcome;
    private Button btnLogin;
    
    // Controles para la traducción
    private Panel pnlTranslation;
    private Label lblSelectLanguages;
    private Panel pnlLanguageSelector;
    private Label lblSourceLanguage;
    private Label lblArrow;
    private Label lblTargetLanguage;
    private Panel pnlSourceText;
    private Label lblSourceText;
    private Panel pnlTargetText;
    private Label lblTargetText;
    private Button btnStartTranslation;
    
    // Controles ocultos para mantener funcionalidad
    private Button btnLogout;
    private Label lblUserInfo;
    private GroupBox grpLanguageConfig;
    private ComboBox cboSourceLanguage;
    private ComboBox cboTargetLanguage;
    private ComboBox cboVoice;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private Panel pnlVBCableInstall;
    private Label lblVBCableMessage;
    private Button btnInstallVBCable;
    
    // Menús contextuales para selección de idiomas
    private ContextMenuStrip menuSourceLanguage;
    private ContextMenuStrip menuTargetLanguage;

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
        this.ClientSize = new System.Drawing.Size(500, 650);
        this.Text = "Real-Time Translator";
        this.BackColor = Color.White;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        // Panel de bienvenida
        this.pnlWelcome = new Panel();
        this.pnlWelcome.Location = new Point(0, 0);
        this.pnlWelcome.Size = new Size(500, 650);
        this.pnlWelcome.BackColor = Color.White;
        this.Controls.Add(this.pnlWelcome);
        
        // Etiqueta de bienvenida
        this.lblWelcome = new Label();
        this.lblWelcome.Text = "Welcome";
        this.lblWelcome.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        this.lblWelcome.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
        this.lblWelcome.Location = new Point(0, 180);
        this.lblWelcome.Size = new Size(500, 50);
        this.pnlWelcome.Controls.Add(this.lblWelcome);
        
        // Botón de inicio de sesión
        this.btnLogin = new Button();
        this.btnLogin.Text = "Log in";
        this.btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.btnLogin.ForeColor = Color.White;
        this.btnLogin.BackColor = Color.FromArgb(78, 135, 248); // Color azul
        this.btnLogin.FlatStyle = FlatStyle.Flat;
        this.btnLogin.FlatAppearance.BorderSize = 0;
        this.btnLogin.Location = new Point(150, 280);
        this.btnLogin.Size = new Size(200, 50);
        this.pnlWelcome.Controls.Add(this.btnLogin);
        
        // Panel de traducción (inicialmente oculto)
        this.pnlTranslation = new Panel();
        this.pnlTranslation.Location = new Point(0, 0);
        this.pnlTranslation.Size = new Size(500, 650);
        this.pnlTranslation.BackColor = Color.White;
        this.pnlTranslation.Visible = false;
        this.Controls.Add(this.pnlTranslation);
        
        // Etiqueta de selección de idiomas
        this.lblSelectLanguages = new Label();
        this.lblSelectLanguages.Text = "Select languages";
        this.lblSelectLanguages.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        this.lblSelectLanguages.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblSelectLanguages.Location = new Point(40, 40);
        this.lblSelectLanguages.Size = new Size(420, 40);
        this.pnlTranslation.Controls.Add(this.lblSelectLanguages);
        
        // Panel selector de idiomas
        this.pnlLanguageSelector = new Panel();
        this.pnlLanguageSelector.Location = new Point(40, 100);
        this.pnlLanguageSelector.Size = new Size(420, 60);
        this.pnlLanguageSelector.BorderStyle = BorderStyle.FixedSingle;
        this.pnlLanguageSelector.BackColor = Color.White;
        this.pnlLanguageSelector.Cursor = Cursors.Hand;
        this.pnlTranslation.Controls.Add(this.pnlLanguageSelector);
        
        // Idioma origen
        this.lblSourceLanguage = new Label();
        this.lblSourceLanguage.Font = new Font("Segoe UI", 12F);
        this.lblSourceLanguage.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblSourceLanguage.Location = new Point(20, 15);
        this.lblSourceLanguage.Size = new Size(150, 30);
        this.lblSourceLanguage.Cursor = Cursors.Hand;
        this.pnlLanguageSelector.Controls.Add(this.lblSourceLanguage);
        
        // Flecha
        this.lblArrow = new Label();
        this.lblArrow.Text = "";
        this.lblArrow.Font = new Font("Segoe UI", 12F);
        this.lblArrow.Location = new Point(200, 15);
        this.lblArrow.Size = new Size(20, 30);
        this.pnlLanguageSelector.Controls.Add(this.lblArrow);
        
        // Idioma destino
        this.lblTargetLanguage = new Label();
        this.lblTargetLanguage.Font = new Font("Segoe UI", 12F);
        this.lblTargetLanguage.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblTargetLanguage.TextAlign = ContentAlignment.MiddleRight;
        this.lblTargetLanguage.Location = new Point(250, 15);
        this.lblTargetLanguage.Size = new Size(150, 30);
        this.lblTargetLanguage.Cursor = Cursors.Hand;
        this.pnlLanguageSelector.Controls.Add(this.lblTargetLanguage);
        
        // Panel de texto origen
        this.pnlSourceText = new Panel();
        this.pnlSourceText.Location = new Point(40, 180);
        this.pnlSourceText.Size = new Size(420, 120);
        this.pnlSourceText.BorderStyle = BorderStyle.FixedSingle;
        this.pnlSourceText.BackColor = Color.White;
        this.pnlTranslation.Controls.Add(this.pnlSourceText);
        
        // Texto origen
        this.lblSourceText = new Label();
        this.lblSourceText.Text = "Hello, how are you?";
        this.lblSourceText.Font = new Font("Segoe UI", 16F);
        this.lblSourceText.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblSourceText.Location = new Point(20, 20);
        this.lblSourceText.Size = new Size(380, 80);
        this.pnlSourceText.Controls.Add(this.lblSourceText);
        
        // Panel de texto destino
        this.pnlTargetText = new Panel();
        this.pnlTargetText.Location = new Point(40, 320);
        this.pnlTargetText.Size = new Size(420, 120);
        this.pnlTargetText.BorderStyle = BorderStyle.FixedSingle;
        this.pnlTargetText.BackColor = Color.White;
        this.pnlTranslation.Controls.Add(this.pnlTargetText);
        
        // Texto destino
        this.lblTargetText = new Label();
        this.lblTargetText.Text = "Hola, ¿cómo estás?";
        this.lblTargetText.Font = new Font("Segoe UI", 16F);
        this.lblTargetText.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblTargetText.Location = new Point(20, 20);
        this.lblTargetText.Size = new Size(380, 80);
        this.pnlTargetText.Controls.Add(this.lblTargetText);
        
        // Botón para iniciar traducción
        this.btnStartTranslation = new Button();
        this.btnStartTranslation.Text = "Start translation";
        this.btnStartTranslation.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.btnStartTranslation.ForeColor = Color.White;
        this.btnStartTranslation.BackColor = Color.FromArgb(78, 135, 248); // Color azul
        this.btnStartTranslation.FlatStyle = FlatStyle.Flat;
        this.btnStartTranslation.FlatAppearance.BorderSize = 0;
        this.btnStartTranslation.Location = new Point(40, 460);
        this.btnStartTranslation.Size = new Size(420, 50);
        this.pnlTranslation.Controls.Add(this.btnStartTranslation);
        
        // Menú contextual para idioma origen
        this.menuSourceLanguage = new ContextMenuStrip(this.components);
        ToolStripMenuItem mnuSourceEnglish = new ToolStripMenuItem("English");
        ToolStripMenuItem mnuSourceSpanish = new ToolStripMenuItem("Español");
        this.menuSourceLanguage.Items.AddRange(new ToolStripItem[] { mnuSourceEnglish, mnuSourceSpanish });
        mnuSourceEnglish.Click += (s, e) => { SetSourceLanguage("English", "en-US"); };
        mnuSourceSpanish.Click += (s, e) => { SetSourceLanguage("Español", "es-ES"); };

        // Menú contextual para idioma destino
        this.menuTargetLanguage = new ContextMenuStrip(this.components);
        ToolStripMenuItem mnuTargetEnglish = new ToolStripMenuItem("English");
        ToolStripMenuItem mnuTargetSpanish = new ToolStripMenuItem("Español");
        this.menuTargetLanguage.Items.AddRange(new ToolStripItem[] { mnuTargetEnglish, mnuTargetSpanish });
        mnuTargetEnglish.Click += (s, e) => { SetTargetLanguage("English", "en"); };
        mnuTargetSpanish.Click += (s, e) => { SetTargetLanguage("Español", "es-ES"); };

        // Conectar menús contextuales a los controles
        this.lblSourceLanguage.Click += (s, e) => { menuSourceLanguage.Show(lblSourceLanguage, new Point(0, lblSourceLanguage.Height)); };
        this.lblTargetLanguage.Click += (s, e) => { menuTargetLanguage.Show(lblTargetLanguage, new Point(0, lblTargetLanguage.Height)); };
        
        // Panel para instalación de VB-Cable
        this.pnlVBCableInstall = new Panel();
        this.pnlVBCableInstall.Location = new Point(40, 120);
        this.pnlVBCableInstall.Size = new Size(420, 250);
        this.pnlVBCableInstall.BackColor = Color.White;
        this.pnlVBCableInstall.BorderStyle = BorderStyle.FixedSingle;
        this.pnlVBCableInstall.Visible = false;
        this.pnlTranslation.Controls.Add(this.pnlVBCableInstall);
        
        this.lblVBCableMessage = new Label();
        this.lblVBCableMessage.Font = new Font("Segoe UI", 9F);
        this.lblVBCableMessage.ForeColor = Color.FromArgb(32, 32, 32);
        this.lblVBCableMessage.Location = new Point(20, 20);
        this.lblVBCableMessage.Size = new Size(380, 140);
        this.lblVBCableMessage.TextAlign = ContentAlignment.TopCenter;
        this.lblVBCableMessage.Text = "Es necesario instalar VB-Cable para utilizar la aplicación.";
        this.pnlVBCableInstall.Controls.Add(this.lblVBCableMessage);
        
        // Botón para instalar VB-Cable
        this.btnInstallVBCable = new Button();
        this.btnInstallVBCable.Text = "Instalar VB-Cable";
        this.btnInstallVBCable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnInstallVBCable.ForeColor = Color.White;
        this.btnInstallVBCable.BackColor = Color.FromArgb(78, 135, 248); // Color azul
        this.btnInstallVBCable.FlatStyle = FlatStyle.Flat;
        this.btnInstallVBCable.FlatAppearance.BorderSize = 0;
        this.btnInstallVBCable.Location = new Point(110, 180);
        this.btnInstallVBCable.Size = new Size(200, 40);
        this.pnlVBCableInstall.Controls.Add(this.btnInstallVBCable);
        
        this.btnLogout = new Button();
        this.btnLogout.Visible = false;
        this.Controls.Add(this.btnLogout);

        this.lblUserInfo = new Label();
        this.lblUserInfo.Visible = false;
        this.Controls.Add(this.lblUserInfo);
        
        this.grpLanguageConfig = new GroupBox();
        this.grpLanguageConfig.Visible = false;
        this.Controls.Add(this.grpLanguageConfig);
        
        this.cboSourceLanguage = new ComboBox();
        this.grpLanguageConfig.Controls.Add(this.cboSourceLanguage);
        
        this.cboTargetLanguage = new ComboBox();
        this.grpLanguageConfig.Controls.Add(this.cboTargetLanguage);
        
        this.cboVoice = new ComboBox();
        this.grpLanguageConfig.Controls.Add(this.cboVoice);

        this.statusStrip = new StatusStrip();
        this.statusStrip.Visible = false;
        this.Controls.Add(this.statusStrip);
        
        this.lblStatus = new ToolStripStatusLabel();
        this.statusStrip.Items.Add(this.lblStatus);
    }

    #endregion
}
