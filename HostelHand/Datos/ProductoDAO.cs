using HostelHand.Modelos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Datos
{
    internal class ProductoDAO
    {
        public List<Producto> ObtenerTodos(bool soloDisponibles = false)
        {
            List<Producto> lista = new List<Producto> ();
            string filtro = soloDisponibles ? "WHERE p.Disponible = 1" : "";

            string query = $@"SELECT p.ID, p.Categoria_ID, c.Nombre AS Nombre_Categoria, 
                                     p.Nombre, p.Descripcion, p.Precio, p.Disponible
                              FROM PRODUCTOS p
                              INNER JOIN CATEGORIA_PRODUCTO c ON p.Categoria_ID = c.ID
                              {filtro}
                              ORDER BY c.Nombre ASC, p.Nombre ASC;";
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(MapearProducto(reader));
                    }
                }
            }
            return lista;
        }

        public List<Producto> ObtenerPorCategoria(int categoriaId, bool soloDisponibles = true)
        {
            List<Producto> lista = new List<Producto>();
            string filtroDisp = soloDisponibles ? "AND p.Disponible = 1" : "";

            string query = $@"SELECT p.ID, p.Categoria_ID, c.Nombre AS Nombre_Categoria, 
                             p.Nombre, p.Descripcion, p.Precio, p.Disponible
                      FROM PRODUCTOS p
                      INNER JOIN CATEGORIA_PRODUCTO c ON p.Categoria_ID = c.ID
                      WHERE p.Categoria_ID = @catId {filtroDisp}
                      ORDER BY p.Nombre ASC;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@catId", categoriaId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearProducto(reader));
                        }
                    }
                }
            }
            return lista;
        }

        public bool Crear(Producto producto)
        {
            string query = @"INSERT INTO PRODUCTOS (Categoria_ID, Nombre, Descripcion, Precio, Disponible)
                             VALUES (@catId, @nombre, @descripcion, @precio, @disponible);";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@catId", producto.CategoriaId);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(producto.Descripcion) ? (object)DBNull.Value : producto.Descripcion);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@disponible", producto.Disponible);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(Producto producto)
        {
            string query = @"UPDATE PRODUCTOS 
                             SET Categoria_ID = @catId, Nombre = @nombre, Descripcion = @descripcion, 
                                 Precio = @precio, Disponible = @disponible
                             WHERE ID = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@catId", producto.CategoriaId);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(producto.Descripcion) ? (object)DBNull.Value : producto.Descripcion);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@disponible", producto.Disponible);
                    cmd.Parameters.AddWithValue("@id", producto.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool CambiarDisponibilidad(int productoId, bool disponible)
        {
            string query = "UPDATE PRODUCTOS SET Disponible = @disponible WHERE ID = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@disponible", disponible);
                    cmd.Parameters.AddWithValue("@id", productoId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Producto MapearProducto(MySqlDataReader reader)
        {
            return new Producto
            {
                Id = Convert.ToInt32(reader["ID"]),
                CategoriaId = Convert.ToInt32(reader["Categoria_ID"]),
                NombreCategoria = reader["Nombre_Categoria"].ToString(),
                Nombre = reader["Nombre"].ToString(),
                Descripcion = reader["Descripcion"] == DBNull.Value ? string.Empty : reader["Descripcion"].ToString(),
                Precio = Convert.ToDecimal(reader["Precio"]),
                Disponible = Convert.ToBoolean(reader["Disponible"])
            };
        }
    }
}
