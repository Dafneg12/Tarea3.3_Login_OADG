using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Tarea3._3_Login_OADG.consultas;
using Tarea3._3_Login_OADG.pojo;

namespace Tarea3._3_Login_OADG.formularios
{
    public partial class frmRegistro : Form
    {
        clsUsuarios user;
        public frmRegistro()
        {
            InitializeComponent();
        }

        public frmRegistro(clsUsuarios usuario)
        {
            InitializeComponent();
            user = usuario;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu(user);
            this.Hide();
            menu.ShowDialog();
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            clsUsuarios usuario = new clsUsuarios();
            usuario.Nombre = txtNombre.Text;
            usuario.ApellidoPaterno = txtApellidoP.Text;
            usuario.ApellidoMaterno = txtApellidoM.Text;
            usuario.Telefono = txtTelefono.Text;
            usuario.Correo = txtCorreo.Text;
            usuario.FechaNac = dtpFechaNacimiento.Value;
            usuario.Usuario = txtUsuario.Text;
            usuario.Contra = txtContra.Text;


            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellidoP.Text) || string.IsNullOrWhiteSpace(txtApellidoM.Text)
                || string.IsNullOrWhiteSpace(txtTelefono.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text) || string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContra.Text) || string.IsNullOrWhiteSpace(txtConfirmarContra.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(txtContra.Text != txtConfirmarContra.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(dtpFechaNacimiento.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser en el futuro.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(txtTelefono.Text.Length < 10)
            {
                MessageBox.Show("El número de teléfono debe tener al menos 10 dígitos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string patron = @"\w+@\w+\.\w+";

            Match match = Regex.Match(txtCorreo.Text, patron);
            if (!match.Success)
            {
                MessageBox.Show("El correo debe tener un fromato correcto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsAgregar agregar = new clsAgregar();
            if(agregar.AgregarUsuario(usuario))
            {
                MessageBox.Show("Usuario registrado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombre.Clear();
                txtApellidoP.Clear();
                txtApellidoM.Clear();
                txtTelefono.Clear();
                txtCorreo.Clear();
                dtpFechaNacimiento.Value = DateTime.Now;
                txtUsuario.Clear();
                txtContra.Clear();
                txtConfirmarContra.Clear();
            }
            else
            {
                MessageBox.Show("Error al registrar el usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
