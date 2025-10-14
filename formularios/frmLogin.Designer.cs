namespace Tarea3._3_Login_OADG.formularios
{
    partial class frmLogin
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
            grbLogin = new GroupBox();
            btnEntrar = new examen.Buttons();
            txtContra = new RoundedTextBox();
            txtUsuario = new RoundedTextBox();
            lblLogin = new Label();
            pcbLogin = new PictureBox();
            grbLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbLogin).BeginInit();
            SuspendLayout();
            // 
            // grbLogin
            // 
            grbLogin.BackColor = Color.White;
            grbLogin.Controls.Add(btnEntrar);
            grbLogin.Controls.Add(txtContra);
            grbLogin.Controls.Add(txtUsuario);
            grbLogin.Controls.Add(lblLogin);
            grbLogin.Controls.Add(pcbLogin);
            grbLogin.Location = new Point(77, 73);
            grbLogin.Name = "grbLogin";
            grbLogin.Size = new Size(924, 490);
            grbLogin.TabIndex = 0;
            grbLogin.TabStop = false;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(255, 160, 145);
            btnEntrar.BackgroundColor = Color.FromArgb(255, 160, 145);
            btnEntrar.BorderColor = Color.PaleVioletRed;
            btnEntrar.BorderRadius = 20;
            btnEntrar.BorderSize = 0;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("HP Simplified Jpan", 12F);
            btnEntrar.ForeColor = Color.Black;
            btnEntrar.Location = new Point(619, 339);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(111, 48);
            btnEntrar.TabIndex = 7;
            btnEntrar.Text = "ENTRAR";
            btnEntrar.TextColor = Color.Black;
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtContra
            // 
            txtContra.AutoHeight = false;
            txtContra.AutoWidth = false;
            txtContra.BackColor = Color.FromArgb(255, 221, 194);
            txtContra.BorderColor = Color.Beige;
            txtContra.BorderRadius = 15;
            txtContra.BorderSize = 1;
            txtContra.Location = new Point(473, 238);
            txtContra.Name = "txtContra";
            txtContra.Padding = new Padding(10, 7, 10, 7);
            txtContra.PasswordChar = '*';
            txtContra.PlaceholderText = "CONTRASEÑA";
            txtContra.Size = new Size(389, 55);
            txtContra.TabIndex = 6;
            txtContra.Texts = "";
            // 
            // txtUsuario
            // 
            txtUsuario.AutoHeight = false;
            txtUsuario.AutoWidth = false;
            txtUsuario.BackColor = Color.FromArgb(255, 221, 194);
            txtUsuario.BorderColor = Color.FromArgb(255, 198, 145);
            txtUsuario.BorderRadius = 15;
            txtUsuario.BorderSize = 1;
            txtUsuario.Location = new Point(473, 118);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Padding = new Padding(10, 7, 10, 7);
            txtUsuario.PasswordChar = '\0';
            txtUsuario.PlaceholderText = "USUARIO";
            txtUsuario.Size = new Size(389, 55);
            txtUsuario.TabIndex = 5;
            txtUsuario.Texts = "";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("HP Simplified Jpan", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.ForeColor = Color.FromArgb(255, 160, 145);
            lblLogin.Location = new Point(641, 68);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(76, 29);
            lblLogin.TabIndex = 1;
            lblLogin.Text = "LOGIN";
            // 
            // pcbLogin
            // 
            pcbLogin.Image = Properties.Resources.login;
            pcbLogin.Location = new Point(0, 0);
            pcbLogin.Name = "pcbLogin";
            pcbLogin.Size = new Size(404, 490);
            pcbLogin.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbLogin.TabIndex = 0;
            pcbLogin.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 198, 145);
            ClientSize = new Size(1077, 636);
            Controls.Add(grbLogin);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmLogin";
            Text = "Login";
            grbLogin.ResumeLayout(false);
            grbLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbLogin).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbLogin;
        private PictureBox pcbLogin;
        private Label lblLogin;
        private RoundedTextBox txtUsuario;
        private RoundedTextBox txtContra;
        private examen.Buttons btnEntrar;
    }
}