using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea3._3_Login_OADG.pojo;

namespace Tarea3._3_Login_OADG.consultas
{
    public class clsSeleccionar
    {
        public DataTable ObtenerUsuarios()
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection cn = new MySqlConnection("server=localhost; database=login; user=root; pwd=Dagu12oa"))
            {
                cn.Open();

                string strSQL = "select usuarioId, nombre, apellidoPaterno, apellidoMaterno, telefono, correo, fechaNac, usuario from usuarios";

                using (MySqlCommand comando = new MySqlCommand(strSQL, cn))
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(comando))
                    {
                        da.Fill(tabla);
                    }
                }
            }

            return tabla;
        }

    }
}
