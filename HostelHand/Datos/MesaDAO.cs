using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HostelHand.Modelos;

namespace HostelHand.Datos
{
    public class MesaDAO
    {
        public List<Mesa> ObtenerTodas()
        {
            List<Mesa> lista = new List<Mesa>();
            String query = "SELECT ID, Numero_Mesa, Estado FROM MESAS ORDER BY Numero_Mesa ASC;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Mesa
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            NumeroMesa = Convert.ToInt32(reader["Numero_Mesa"]),
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }
        public bool ActualzarEstado(int mesaId, String nuevoEstado)
        {
            String query = "UPDATE MESAS SET Estado = @estado WERE ID = @id";

            using(MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand (query, conn))
                {
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", mesaId);
                    return cmd.ExecuteNonQuery()> 0;
                }
            }
        }
    }
}
