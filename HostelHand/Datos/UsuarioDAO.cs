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
                            usuarioEncontrado = new Usuario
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
                    }

                }
            }
            return usuarioEncontrado;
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
    }
}
