namespace RealTimeTranslator
{
    partial class VirtualDeviceSetupForm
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
            this.ClientSize = new System.Drawing.Size(500, 450);
            this.Text = "Configuración Voicemeeter";
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Panel principal
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Size = new System.Drawing.Size(500, 450);
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlMain);

            // Etiqueta del título
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "Se Requiere Instalar Voicemeeter";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblTitle.Location = new System.Drawing.Point(40, 40);
            this.lblTitle.Size = new System.Drawing.Size(420, 40);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.pnlMain.Controls.Add(this.lblTitle);
            
            // Panel para instalación de Voicemeeter
            this.pnlVBCableInstall = new System.Windows.Forms.Panel();
            this.pnlVBCableInstall.Location = new System.Drawing.Point(40, 100); // Ajustar posición
            this.pnlVBCableInstall.Size = new System.Drawing.Size(420, 280); // Ajustar tamaño
            this.pnlVBCableInstall.BackColor = System.Drawing.Color.White;
            this.pnlVBCableInstall.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.pnlVBCableInstall);
            
            // Etiqueta de mensaje para Voicemeeter
            this.lblVBCableMessage = new System.Windows.Forms.Label();
            this.lblVBCableMessage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVBCableMessage.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblVBCableMessage.Location = new System.Drawing.Point(20, 20);
            this.lblVBCableMessage.Size = new System.Drawing.Size(380, 180); // Más altura para el texto
            this.lblVBCableMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblVBCableMessage.Text = "🔊 Se requiere instalar el dispositivo virtual Voicemeeter\n\nPara que la aplicación funcione correctamente\nes necesario instalar el dispositivo Voicemeeter.\n\nPor favor, haz clic en el botón de abajo.\n\nSe abrirá el instalador, solo presiona\n\"Install Driver\" y espera a que termine.";// Texto se establece en el .cs
            this.pnlVBCableInstall.Controls.Add(this.lblVBCableMessage);
            
            // Botón para instalar Voicemeeter
            this.btnInstallVBCable = new System.Windows.Forms.Button();
            this.btnInstallVBCable.Text = "Instalar Voicemeeter";
            this.btnInstallVBCable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInstallVBCable.ForeColor = System.Drawing.Color.White;
            this.btnInstallVBCable.BackColor = System.Drawing.Color.FromArgb(78, 135, 248); // Color azul
            this.btnInstallVBCable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInstallVBCable.FlatAppearance.BorderSize = 0;
            this.btnInstallVBCable.Location = new System.Drawing.Point(110, 220); // Ajustar posición Y
            this.btnInstallVBCable.Size = new System.Drawing.Size(200, 40);
            // El evento Click se asignará en el archivo .cs principal
            this.pnlVBCableInstall.Controls.Add(this.btnInstallVBCable);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlVBCableInstall;
        private System.Windows.Forms.Label lblVBCableMessage;
        private System.Windows.Forms.Button btnInstallVBCable;
    }
} 