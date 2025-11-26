using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_MELI2
{
    internal class Conexion
    {
        public static SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection("Server=AP2-PC06\\SQLEXPRESS;Database=ColegioDB;Integrated Security=True;");
                cn.Open();
                return cn;
        }
    }
}