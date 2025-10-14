namespace Tarea3._3_Login_OADG.formularios
{
    partial class frmUsuarios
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
            panelVer = new Panel();
            pcbRegresar = new PictureBox();
            lblVerUsuarios = new Label();
            dgvUsuarios = new DataGridView();
            panelVer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbRegresar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // panelVer
            // 
            panelVer.BackColor = Color.FromArgb(255, 212, 140);
            panelVer.Controls.Add(pcbRegresar);
            panelVer.Controls.Add(lblVerUsuarios);
            panelVer.Location = new Point(-1, -1);
            panelVer.Name = "panelVer";
            panelVer.Size = new Size(1163, 65);
            panelVer.TabIndex = 2;
            // 
            // pcbRegresar
            // 
            pcbRegresar.BackgroundImageLayout = ImageLayout.None;
            pcbRegresar.Image = Properties.Resources.deshacer;
            pcbRegresar.Location = new Point(10, 15);
            pcbRegresar.Name = "pcbRegresar";
            pcbRegresar.Size = new Size(39, 33);
            pcbRegresar.SizeMode = PictureBoxSizeMode.Zoom;
            pcbRegresar.TabIndex = 1;
            pcbRegresar.TabStop = false;
            pcbRegresar.Click += pcbRegresar_Click;
            // 
            // lblVerUsuarios
            // 
            lblVerUsuarios.AutoSize = true;
            lblVerUsuarios.Font = new Font("Candara", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVerUsuarios.Location = new Point(70, 15);
            lblVerUsuarios.Name = "lblVerUsuarios";
            lblVerUsuarios.Size = new Size(160, 35);
            lblVerUsuarios.TabIndex = 0;
            lblVerUsuarios.Text = "Ver usuarios";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(17, 91);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(1125, 575);
            dgvUsuarios.TabIndex = 3;
            // 
            // frmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 212);
            ClientSize = new Size(1159, 695);
            Controls.Add(dgvUsuarios);
            Controls.Add(panelVer);
            Name = "frmUsuarios";
            Text = "Usuarios";
            Load += frmUsuarios_Load;
            panelVer.ResumeLayout(false);
            panelVer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbRegresar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelVer;
        private PictureBox pcbRegresar;
        private Label lblVerUsuarios;
        private DataGridView dgvUsuarios;
    }
}