using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tarea3._3_Login_OADG.pojo;

namespace Tarea3._3_Login_OADG.formularios
{
    public partial class frmMenu : Form
    {
        clsUsuarios user;
        public frmMenu()
        {
            InitializeComponent();

        }

        public frmMenu(clsUsuarios usuario)
        {
            InitializeComponent();
            lblUsuario.Text = usuario.Usuario.ToUpper();
            user = usuario;
        }

        private void buttons1_Click(object sender, EventArgs e)
        {
            frmRegistro registrar = new frmRegistro();
            this.Hide();
            registrar.ShowDialog();
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            frmRegistro registro = new frmRegistro(user);
            this.Hide();
            registro.ShowDialog();
            this.Close();
        }

        private void btnVerUsuarios_Click(object sender, EventArgs e)
        {
            frmUsuarios ver = new frmUsuarios(user);
            this.Hide();
            ver.ShowDialog();
            this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            this.Hide();
            login.ShowDialog();
            this.Close();
        }


        private void btnRegistrar_CursorChanged(object sender, EventArgs e)
        {
            btnRegistrar.BackColor = Color.FromArgb(255, 177, 149);
        }
    }
}
