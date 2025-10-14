namespace Tarea3._3_Login_OADG.formularios
{
    partial class frmMenu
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
            panelMenu = new Panel();
            lblUsuario = new Label();
            pcbUsuario = new PictureBox();
            lblMenu = new Label();
            panel2 = new Panel();
            btnSalir = new Button();
            btnRegistrar = new Button();
            btnVerUsuarios = new Button();
            lblBienvenido = new Label();
            pcbImg1 = new PictureBox();
            pcbImg2 = new PictureBox();
            pcbImg3 = new PictureBox();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbUsuario).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbImg1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbImg2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbImg3).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(255, 195, 140);
            panelMenu.Controls.Add(lblUsuario);
            panelMenu.Controls.Add(pcbUsuario);
            panelMenu.Controls.Add(lblMenu);
            panelMenu.Location = new Point(-1, -1);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(843, 65);
            panelMenu.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(573, 10);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(180, 46);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "user";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pcbUsuario
            // 
            pcbUsuario.Image = Properties.Resources.cuenta1;
            pcbUsuario.Location = new Point(759, 3);
            pcbUsuario.Name = "pcbUsuario";
            pcbUsuario.Size = new Size(72, 59);
            pcbUsuario.SizeMode = PictureBoxSizeMode.Zoom;
            pcbUsuario.TabIndex = 1;
            pcbUsuario.TabStop = false;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.Location = new Point(13, 16);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(219, 34);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "Menu principal";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 212, 140);
            panel2.Controls.Add(btnSalir);
            panel2.Controls.Add(btnRegistrar);
            panel2.Controls.Add(btnVerUsuarios);
            panel2.Location = new Point(-2, 64);
            panel2.Name = "panel2";
            panel2.Size = new Size(176, 421);
            panel2.TabIndex = 2;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 212, 140);
            btnSalir.FlatStyle = FlatStyle.Popup;
            btnSalir.Font = new Font("Century Gothic", 12F);
            btnSalir.ForeColor = Color.Black;
            btnSalir.Location = new Point(0, 172);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(176, 85);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(255, 212, 140);
            btnRegistrar.FlatStyle = FlatStyle.Popup;
            btnRegistrar.Font = new Font("Century Gothic", 12F);
            btnRegistrar.ForeColor = Color.Black;
            btnRegistrar.Location = new Point(0, 0);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(176, 85);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.CursorChanged += btnRegistrar_CursorChanged;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVerUsuarios
            // 
            btnVerUsuarios.BackColor = Color.FromArgb(255, 212, 140);
            btnVerUsuarios.FlatStyle = FlatStyle.Popup;
            btnVerUsuarios.Font = new Font("Century Gothic", 12F);
            btnVerUsuarios.ForeColor = Color.Black;
            btnVerUsuarios.Location = new Point(0, 86);
            btnVerUsuarios.Name = "btnVerUsuarios";
            btnVerUsuarios.Size = new Size(176, 85);
            btnVerUsuarios.TabIndex = 4;
            btnVerUsuarios.Text = "Ver usuarios";
            btnVerUsuarios.UseVisualStyleBackColor = false;
            btnVerUsuarios.Click += btnVerUsuarios_Click;
            // 
            // lblBienvenido
            // 
            lblBienvenido.Font = new Font("Century Gothic", 12F);
            lblBienvenido.Location = new Point(197, 90);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(176, 48);
            lblBienvenido.TabIndex = 3;
            lblBienvenido.Text = "Bienvenido";
            // 
            // pcbImg1
            // 
            pcbImg1.Image = Properties.Resources.img11;
            pcbImg1.Location = new Point(201, 150);
            pcbImg1.Name = "pcbImg1";
            pcbImg1.Size = new Size(193, 287);
            pcbImg1.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbImg1.TabIndex = 4;
            pcbImg1.TabStop = false;
            // 
            // pcbImg2
            // 
            pcbImg2.Image = Properties.Resources.img2;
            pcbImg2.Location = new Point(411, 150);
            pcbImg2.Name = "pcbImg2";
            pcbImg2.Size = new Size(193, 287);
            pcbImg2.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbImg2.TabIndex = 5;
            pcbImg2.TabStop = false;
            // 
            // pcbImg3
            // 
            pcbImg3.Image = Properties.Resources.img3;
            pcbImg3.Location = new Point(620, 150);
            pcbImg3.Name = "pcbImg3";
            pcbImg3.Size = new Size(193, 287);
            pcbImg3.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbImg3.TabIndex = 6;
            pcbImg3.TabStop = false;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 212);
            ClientSize = new Size(842, 481);
            Controls.Add(pcbImg3);
            Controls.Add(pcbImg2);
            Controls.Add(pcbImg1);
            Controls.Add(lblBienvenido);
            Controls.Add(panel2);
            Controls.Add(panelMenu);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmMenu";
            Text = "Menu";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbUsuario).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pcbImg1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbImg2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbImg3).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelMenu;
        private Panel panel2;
        private Button btnSalir;
        private Button btnRegistrar;
        private Button btnVerUsuarios;
        private Label lblUsuario;
        private PictureBox pcbUsuario;
        private Label lblMenu;
        private Label lblBienvenido;
        private PictureBox pcbImg1;
        private PictureBox pcbImg2;
        private PictureBox pcbImg3;
    }
}