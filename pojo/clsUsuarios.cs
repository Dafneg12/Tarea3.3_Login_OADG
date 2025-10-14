using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea3._3_Login_OADG.pojo
{
    public class clsUsuarios
    {
        private int usuarioId;
        private string nombre;
        private string apellidoPaterno;
        private string apellidoMaterno;
        private string telefono;
        private string correo;
        private DateTime fechaNac;
        private string usuario;
        private string contra;

        public int UsuarioId
        {
            get
            {
                return usuarioId;
            }
            set
            {
                usuarioId = value;
            }
        }

        public string Nombre
        {
            get
            {
                return nombre;
            }
            set
            {
                nombre = value;
            }
        }

        public string ApellidoPaterno
        {
            get
            {
                return apellidoPaterno;
            }
            set
            {
                apellidoPaterno = value;
            }
        }

        public string ApellidoMaterno
        {
            get
            {
                return apellidoMaterno;
            }
            set
            {
                apellidoMaterno = value;
            }
        }

        public string Telefono
        {
            get
            {
                return telefono;
            }
            set
            {
                telefono = value;
            }
        }

        public string Correo
        {
            get
            {
                return correo;
            }
            set
            {
                correo = value;
            }
        }

        public DateTime FechaNac
        {
            get
            {
                return fechaNac;
            }
            set
            {
                fechaNac = value;
            }
        }

        public string Usuario
        {
            get
            {
                return usuario;
            }
            set
            {
                usuario = value;
            }
        }

        public string Contra
        {
            get
            {
                return contra;
            }
            set
            {
                contra = value;
            }
        }
    }
}
