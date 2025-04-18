namespace RealTimeTranslator
{
    partial class LoginForm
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

            // Panel de bienvenida
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.pnlWelcome.Location = new System.Drawing.Point(0, 0);
            this.pnlWelcome.Size = new System.Drawing.Size(500, 650);
            this.pnlWelcome.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlWelcome);
            
            // Etiqueta de bienvenida
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblWelcome.Text = "Bienvenido";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.Location = new System.Drawing.Point(0, 180);
            this.lblWelcome.Size = new System.Drawing.Size(500, 50);
            this.pnlWelcome.Controls.Add(this.lblWelcome);
            
            // Botón de inicio de sesión
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnLogin.Text = "Iniciar Sesión";
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(78, 135, 248);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Location = new System.Drawing.Point(150, 280);
            this.btnLogin.Size = new System.Drawing.Size(200, 50);
            this.pnlWelcome.Controls.Add(this.btnLogin);
        }

        #endregion

        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogin;
    }
} 