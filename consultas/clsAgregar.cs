using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea3._3_Login_OADG.pojo;

namespace Tarea3._3_Login_OADG.consultas
{
    public class clsAgregar
    {
        public bool AgregarUsuario(clsUsuarios usuario)
        {
            /// CREAR LA CONEXIÓN, CONFIGURAR Y ABRIRLA
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = "server=localhost; database=login; user=root; pwd=Dagu12oa";
            cn.Open();

            /// AGREGAR EL REGISTRO A LA BASE DE DATOS
            string strSQL = "insert into usuarios (nombre, apellidoPaterno, apellidoMaterno, telefono, correo, fechaNac, usuario, password)" +
                " values (@Nombre, @ApellidoPaterno, @ApellidoMaterno, @Telefono, @Correo, @FechaNac, @Usuario, sha1(@Contra))";

            MySqlCommand comando = new MySqlCommand(strSQL, cn);
            comando.Parameters.AddWithValue("Nombre", usuario.Nombre);
            comando.Parameters.AddWithValue("ApellidoPaterno", usuario.ApellidoPaterno);
            comando.Parameters.AddWithValue("ApellidoMaterno", usuario.ApellidoMaterno);
            comando.Parameters.AddWithValue("Telefono", usuario.Telefono);
            comando.Parameters.AddWithValue("Correo", usuario.Correo);
            comando.Parameters.AddWithValue("FechaNac", usuario.FechaNac.Date);
            comando.Parameters.AddWithValue("Usuario", usuario.Usuario);
            comando.Parameters.AddWithValue("Contra", usuario.Contra);
            comando.ExecuteNonQuery();

            /// FINALIZAMOS LA CONEXION CERRAMOS TODO
            comando.Dispose();
            cn.Close();
            cn.Dispose();

            return true;
        }
    }
}
