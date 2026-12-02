using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Datos
{
    public class ConexionDB
    {
        private static readonly string cadenaConexion =
            ConfigurationManager.ConnectionStrings["HostelHandDB"].ConnectionString;

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}
