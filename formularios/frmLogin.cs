using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tarea3._3_Login_OADG.consultas;
using Tarea3._3_Login_OADG.pojo;

namespace Tarea3._3_Login_OADG.formularios
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            clsUsuarios usuario = new clsUsuarios();
            usuario.Usuario = txtUsuario.Texts.Trim();
            usuario.Contra = txtContra.Texts.Trim();

            // Validaciones
            if (string.IsNullOrWhiteSpace(txtUsuario.Texts) || string.IsNullOrWhiteSpace(txtContra.Texts))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            try
            {
                clsConsultar cons = new clsConsultar();

                int revisar = cons.ConsultarUsuario(usuario);

                if (revisar > 0)
                {
                    MessageBox.Show("Usuario encontrado", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    frmMenu menu = new frmMenu(usuario);
                    this.Hide();
                    menu.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos." + revisar, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al intentar iniciar sesión:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
