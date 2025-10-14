using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea3._3_Login_OADG.pojo;

namespace Tarea3._3_Login_OADG.consultas
{
    public class clsConsultar
    {
        public int ConsultarUsuario(clsUsuarios usuario)
        {
            /// CREAR LA CONEXIÓN, CONFIGURAR Y ABRIRLA
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = "server=localhost; database=login; user=root; pwd=Dagu12oa";
            cn.Open();

            /// CONSULTA
            string strSQL = "select count(*) from usuarios where usuario = @usuario and password = sha1(@password)";

            MySqlCommand comando = new MySqlCommand(strSQL, cn);
            comando.Parameters.AddWithValue("@usuario", usuario.Usuario);
            comando.Parameters.AddWithValue("@password", usuario.Contra);
            
            int resultado = Convert.ToInt32(comando.ExecuteScalar());

            // comando.ExecuteNonQuery();

            /// FINALIZAMOS LA CONEXION CERRAMOS TODO
            comando.Dispose();
            cn.Close();
            cn.Dispose();

            if (resultado > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
