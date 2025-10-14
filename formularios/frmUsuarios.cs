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
    public partial class frmUsuarios : Form
    {
        clsUsuarios user;
        public frmUsuarios()
        {
            InitializeComponent();
        }

        public frmUsuarios(clsUsuarios usuario)
        {
            InitializeComponent();
            user = usuario;
        }

        private void pcbRegresar_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu(user);
            this.Hide();
            menu.ShowDialog();
            this.Close();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            clsSeleccionar seleccionar = new clsSeleccionar();
            DataTable datos = seleccionar.ObtenerUsuarios();

            dgvUsuarios.DataSource = datos;
        }
    }
}
