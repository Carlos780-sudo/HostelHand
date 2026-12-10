using HostelHand.Modelos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Datos
{
    public class CategoriaDAO
    {
        public List<CategoriaProducto> ObtenerTodas()
        {
            List<CategoriaProducto> lista = new List<CategoriaProducto>();
            string query = "SELECT ID, nombre From CATEGORIA_PRODUCTO ORDER BY Nombre ASC;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new CategoriaProducto
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Nombre = reader["Nombre"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public bool ExisteNombre(string nombre, int excluirId = 0)
        {
            string query = "SELEC COUNT(*) FROM CATEGORIA_PRODUCTO WHERE Nombre = @nombre AND ID <> @id;";
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@id", excluirId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool Crear(CategoriaProducto categoria)
        {
            string query = "INSERT INTO CATEGORIA_PRODUCTO (Nombre) VALUES (@nombre);";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", categoria.Nombre);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(CategoriaProducto categoria)
        {
            string query = "UPDATE CATEGORIA_PRODUCTO SET Nombre = @nombre WHERE ID = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", categoria.Nombre);
                    cmd.Parameters.AddWithValue("@id", categoria.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool TieneProductosAsociados(int categoriaId)
        {
            string query = "SELECT COUNT(*) FROM PRODUCTOS WHERE Categoria_ID = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", categoriaId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            string query = "DELETE FROM CATEGORIA_PRODUCTO WHERE ID = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
     }
    }   
