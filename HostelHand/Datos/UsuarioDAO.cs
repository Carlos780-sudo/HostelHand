using HostelHand.Modelos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Datos
{
    public class UsuarioDAO
    {
        public Usuario ValidarLogin(String username, String PasswordPlano)
        {
            Usuario usuarioEncontrado = null;
            String hash = GenerarSha256(PasswordPlano);
            String query = @"SELECT u.ID_Usuario, u.Nombre, u.Apellido, u.Username, 
                                    u.Rol_ID, r.Nombre_Rol, u.Fecha_Ingreso, u.Activo
                             FROM USUARIOS u
                             INNER JOIN ROLES r ON u.Rol_ID = r.ID
                             WHERE u.Username = @username 
                               AND u.Password_Hash = @hash 
                               AND u.Activo = 1
                             LIMIT 1;";
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@hash", hash);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuarioEncontrado = MapearUsuario(reader);
                                
                        }
                    }

                }
            }
            return usuarioEncontrado;
        }
       public List<Usuario> ObtenerTodos()
        {
            List<Usuario> lista = new List<Usuario>();
            String query = @"SELECT u.ID_Usuario, u.Nombre, u.Apellido, u.Username,
                                    u.Rol_ID, r.Nombre_Rol, u.Fecha_Ingreso, u.Activo
                            FROM USUARIOS u
                            INNER JOIN ROLES r ON u.Rol_ID = r.ID
                            ORDER BY u.Activo DESC, u.Nombre ASC;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using(MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) 
                    {
                        lista.Add(MapearUsuario(reader));
                    }
                }   
            }
            return lista;
    }
        public List<Rol> ObtenerRoles()
        {
            List<Rol> roles = new List<Rol>();
            String query = "SELECT ID, Nombre_Rol FROM ROLES ORDER BY ID ASC;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Rol
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            NombreRol = reader["Nombre_Rol"].ToString()
                        });
                    }
                }
            }
            return roles;
        }

        public bool ExisteUsername(string username, int ExcluirIdUsuario = 0)
        {
            string query = "SELECT COUNT(*) FROM USUARIOS WHERE Username = @username AND ID_Usuario <> @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand (query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@id", ExcluirIdUsuario);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
        public bool Crear(Usuario nuevoUsuario, String passwordPlano)
        {
            string query = @"INSERT INTO USUARIOS (Nombre, Apellido, Username, Password_Hash, Rol_ID, Fecha_Ingreso, Activo)
                             VALUES (@nombre, @apellido, @username, @hash, @rolId, @fechaIngreso, @activo);";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {  
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nuevoUsuario.Nombre);
                    cmd.Parameters.AddWithValue("@apellido", nuevoUsuario.Apellido);
                    cmd.Parameters.AddWithValue("@username", nuevoUsuario.Username);
                    cmd.Parameters.AddWithValue("@hash", GenerarSha256(passwordPlano));
                    cmd.Parameters.AddWithValue("@rolId", nuevoUsuario.RolId);
                    cmd.Parameters.AddWithValue("@fechaIngreso", nuevoUsuario.FechaIngreso.Date);
                    cmd.Parameters.AddWithValue("@activo", nuevoUsuario.Activo);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ActualizarDatos(Usuario usuario)
        {
            string query = @"UPDATE USUARIOS 
                             SET Nombre = @nombre, Apellido = @apellido, Username = @username, 
                                 Rol_ID = @rolId, Activo = @activo
                             WHERE ID_Usuario = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@apellido", usuario.Apellido);
                    cmd.Parameters.AddWithValue("@username", usuario.Username);
                    cmd.Parameters.AddWithValue("@rolId", usuario.RolId);
                    cmd.Parameters.AddWithValue("@activo", usuario.Activo);
                    cmd.Parameters.AddWithValue("@id", usuario.IdUsuario);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CambiarPassword(int idUsuario, String nuevaPasswordPlano)
        {
            string query = "UPDATE USUARIOS SET Password_Hash = @hash WHERE ID_Usuario = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@hash", GenerarSha256(nuevaPasswordPlano));
                    cmd.Parameters.AddWithValue("@id", idUsuario);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CambiarEstadoActivo(int idUsuario, bool activo)
        {
            string query = "UPDATE USUARIOS SET Activo = @activo WHERE ID_Usuario = @id;";

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@activo", activo);
                    cmd.Parameters.AddWithValue("@id", idUsuario);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Usuario MapearUsuario(MySqlDataReader reader)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(reader["ID_Usuario"]),
                Nombre = reader["Nombre"].ToString(),
                Apellido = reader["Apellido"].ToString(),
                Username = reader["Username"].ToString(),
                RolId = Convert.ToInt32(reader["Rol_ID"]),
                NombreRol = reader["Nombre_Rol"].ToString(),
                FechaIngreso = Convert.ToDateTime(reader["Fecha_Ingreso"]),
                Activo = Convert.ToBoolean(reader["Activo"])
            };
        }

        public static string GenerarSha256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
