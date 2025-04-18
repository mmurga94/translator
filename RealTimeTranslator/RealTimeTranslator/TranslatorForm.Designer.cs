namespace RealTimeTranslator
{
    partial class TranslatorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 650);
            this.Text = "Traductor en Tiempo Real";
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            // Evento FormClosing se asigna en el .cs principal
            // Panel de traducción
            pnlTranslation = new Panel();
            pnlTranslation.Location = new Point(0, 0);
            pnlTranslation.Size = new Size(500, 600);
            pnlTranslation.BackColor = Color.White;
            Controls.Add(pnlTranslation);
            // Etiqueta de información del usuario
            lblUserInfo = new Label();
            lblUserInfo.Text = "Usuario: ";
            lblUserInfo.Font = new Font("Segoe UI", 9F);
            lblUserInfo.ForeColor = Color.FromArgb(32, 32, 32);
            lblUserInfo.Location = new Point(10, 10);
            lblUserInfo.Size = new Size(380, 20);
            pnlTranslation.Controls.Add(lblUserInfo);
            // Botón para cerrar sesión
            btnLogout = new Button();
            btnLogout.Text = "Cerrar Sesión";
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.ForeColor = Color.Black;
            btnLogout.BackColor = Color.FromArgb(220, 220, 220);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Location = new Point(400, 8);
            btnLogout.Size = new Size(80, 25);
            // Evento Click se asigna en el .cs principal
            pnlTranslation.Controls.Add(btnLogout);
            // Etiqueta de selección de idiomas
            lblSelectLanguages = new Label();
            lblSelectLanguages.Text = "Seleccionar Idiomas";
            lblSelectLanguages.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSelectLanguages.ForeColor = Color.FromArgb(32, 32, 32);
            lblSelectLanguages.Location = new Point(40, 50);
            lblSelectLanguages.Size = new Size(420, 45);
            lblSelectLanguages.TextAlign = ContentAlignment.MiddleCenter;
            pnlTranslation.Controls.Add(lblSelectLanguages);
            // Etiqueta "De" (From)
            lblFrom = new Label();
            lblFrom.Text = "De";
            lblFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFrom.ForeColor = Color.FromArgb(100, 100, 100);
            lblFrom.Location = new Point(60, 100);
            lblFrom.Size = new Size(150, 20);
            pnlTranslation.Controls.Add(lblFrom);
            // Etiqueta "A" (To)
            lblTo = new Label();
            lblTo.Text = "A";
            lblTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTo.ForeColor = Color.FromArgb(100, 100, 100);
            lblTo.Location = new Point(290, 100);
            lblTo.Size = new Size(150, 20);
            lblTo.TextAlign = ContentAlignment.TopRight;
            pnlTranslation.Controls.Add(lblTo);
            // Panel selector de idiomas
            pnlLanguageSelector = new Panel();
            pnlLanguageSelector.Location = new Point(40, 125);
            pnlLanguageSelector.Size = new Size(420, 60);
            pnlLanguageSelector.BorderStyle = BorderStyle.FixedSingle;
            pnlLanguageSelector.BackColor = Color.White;
            pnlLanguageSelector.Cursor = Cursors.Hand;
            pnlTranslation.Controls.Add(pnlLanguageSelector);
            // Idioma origen
            lblSourceLanguage = new Label();
            lblSourceLanguage.Text = "English ▼";
            lblSourceLanguage.Font = new Font("Segoe UI", 12F);
            lblSourceLanguage.ForeColor = Color.FromArgb(32, 32, 32);
            lblSourceLanguage.Location = new Point(20, 15);
            lblSourceLanguage.Size = new Size(150, 30);
            lblSourceLanguage.Cursor = Cursors.Hand;
            // Evento Click se asigna en el .cs principal
            pnlLanguageSelector.Controls.Add(lblSourceLanguage);
            // Flecha
            lblArrow = new Label();
            lblArrow.Text = "⇄";
            lblArrow.Font = new Font("Segoe UI", 16F);
            lblArrow.ForeColor = Color.FromArgb(100, 100, 100);
            lblArrow.Location = new Point(190, 15);
            lblArrow.Size = new Size(40, 30);
            lblArrow.TextAlign = ContentAlignment.MiddleCenter;
            pnlLanguageSelector.Controls.Add(lblArrow);
            // Idioma destino
            lblTargetLanguage = new Label();
            lblTargetLanguage.Text = "Español ▼";
            lblTargetLanguage.Font = new Font("Segoe UI", 12F);
            lblTargetLanguage.ForeColor = Color.FromArgb(32, 32, 32);
            lblTargetLanguage.TextAlign = ContentAlignment.MiddleRight;
            lblTargetLanguage.Location = new Point(250, 15);
            lblTargetLanguage.Size = new Size(150, 30);
            lblTargetLanguage.Cursor = Cursors.Hand;
            // Evento Click se asigna en el .cs principal
            pnlLanguageSelector.Controls.Add(lblTargetLanguage);
            // Panel de texto origen
            pnlSourceText = new Panel();
            pnlSourceText.Location = new Point(40, 210);
            pnlSourceText.Size = new Size(420, 120);
            pnlSourceText.BorderStyle = BorderStyle.FixedSingle;
            pnlSourceText.BackColor = Color.FromArgb(245, 245, 245);
            pnlTranslation.Controls.Add(pnlSourceText);
            // Texto origen
            lblSourceText = new Label();
            lblSourceText.Text = "";
            lblSourceText.Font = new Font("Segoe UI", 14F);
            lblSourceText.ForeColor = Color.FromArgb(32, 32, 32);
            lblSourceText.Location = new Point(15, 15);
            lblSourceText.Size = new Size(390, 90);
            lblSourceText.BackColor = Color.Transparent;
            pnlSourceText.Controls.Add(lblSourceText);
            // Panel de texto destino
            pnlTargetText = new Panel();
            pnlTargetText.Location = new Point(40, 345);
            pnlTargetText.Size = new Size(420, 120);
            pnlTargetText.BorderStyle = BorderStyle.FixedSingle;
            pnlTargetText.BackColor = Color.FromArgb(245, 245, 245);
            pnlTranslation.Controls.Add(pnlTargetText);
            // Texto destino
            lblTargetText = new Label();
            lblTargetText.Text = "";
            lblTargetText.Font = new Font("Segoe UI", 14F);
            lblTargetText.ForeColor = Color.FromArgb(32, 32, 32);
            lblTargetText.Location = new Point(15, 15);
            lblTargetText.Size = new Size(390, 90);
            lblTargetText.BackColor = Color.Transparent;
            pnlTargetText.Controls.Add(lblTargetText);
            // Botón para iniciar/detener traducción
            btnStartTranslation = new Button();
            btnStartTranslation.Text = "Iniciar Traducción";
            btnStartTranslation.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStartTranslation.ForeColor = Color.White;
            btnStartTranslation.BackColor = Color.FromArgb(78, 135, 248);
            btnStartTranslation.FlatStyle = FlatStyle.Flat;
            btnStartTranslation.FlatAppearance.BorderSize = 0;
            btnStartTranslation.Location = new Point(40, 490);
            btnStartTranslation.Size = new Size(420, 50);
            // Evento Click se asigna en el .cs principal
            pnlTranslation.Controls.Add(btnStartTranslation);
            // Barra de estado
            statusStrip = new StatusStrip();
            statusStrip.BackColor = Color.FromArgb(240, 240, 240);
            statusStrip.Location = new Point(0, 628);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(500, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            Controls.Add(statusStrip);
            lblStatus = new ToolStripStatusLabel();
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 17);
            lblStatus.Text = "Listo";
            statusStrip.Items.Add(lblStatus);
            // Controles ocultos para selección de idiomas
            cboSourceLanguage = new ComboBox();
            cboTargetLanguage = new ComboBox();
            cboVoice = new ComboBox();
            cboSourceLanguage.Visible = false;
            cboTargetLanguage.Visible = false;
            cboVoice.Visible = false;
            Controls.Add(cboSourceLanguage);
            Controls.Add(cboTargetLanguage);
            Controls.Add(cboVoice);
            // Menús contextuales para selección de idiomas
            menuSourceLanguage = new ContextMenuStrip(components);
            menuTargetLanguage = new ContextMenuStrip(components);
            ToolStripMenuItem mnuSourceEnglish = new ToolStripMenuItem("English");
            ToolStripMenuItem mnuSourceSpanish = new ToolStripMenuItem("Español");
            ToolStripMenuItem mnuTargetEnglish = new ToolStripMenuItem("English");
            ToolStripMenuItem mnuTargetSpanish = new ToolStripMenuItem("Español");
            menuSourceLanguage.Items.AddRange(new ToolStripItem[] { mnuSourceEnglish, mnuSourceSpanish });
            menuTargetLanguage.Items.AddRange(new ToolStripItem[] { mnuTargetEnglish, mnuTargetSpanish });
            // Eventos Click se asignan en el .cs principal
        }

        #endregion

        private System.Windows.Forms.Panel pnlTranslation;
        private System.Windows.Forms.Label lblSelectLanguages;
        private System.Windows.Forms.Panel pnlLanguageSelector;
        private System.Windows.Forms.Label lblSourceLanguage;
        private System.Windows.Forms.Label lblArrow;
        private System.Windows.Forms.Label lblTargetLanguage;
        private System.Windows.Forms.Panel pnlSourceText;
        private System.Windows.Forms.Label lblSourceText;
        private System.Windows.Forms.Panel pnlTargetText;
        private System.Windows.Forms.Label lblTargetText;
        private System.Windows.Forms.Button btnStartTranslation;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.ComboBox cboSourceLanguage;
        private System.Windows.Forms.ComboBox cboTargetLanguage;
        private System.Windows.Forms.ComboBox cboVoice;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ContextMenuStrip menuSourceLanguage;
        private System.Windows.Forms.ContextMenuStrip menuTargetLanguage;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
    }
} 