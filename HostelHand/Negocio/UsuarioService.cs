using HostelHand.Datos;
using HostelHand.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Negocio
{
    internal class UsuarioService
    {
        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();
        
        public Usuario IniciarSesion(String username, String password)
        {
            if(String.IsNullOrWhiteSpace(username) || String.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException("Debes introducir usuario y contraseña");

            Usuario usuario = usuarioDAO.ValidarLogin(username.Trim(), password.Trim());

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");
            if (!usuario.Activo)
                throw new UnauthorizedAccessException("El usuario esta desactivado contacte con un administrador");
            
            SesionActual.UsuarioLogueado = usuario;
            return usuario;
        }

        public void CerrarSesion()
        {
            SesionActual.UsuarioLogueado = null;
        }

        public List<Usuario> ListarUsuarios() => usuarioDAO.ObtenerTodos();

        public List<Rol> ListarRoles() => usuarioDAO.ObtenerRoles();

        public void RegistrarUsuario(Usuario usuario, String passwordPlano)
        {
            ValidarDatosBasicos(usuario);

            if (String.IsNullOrWhiteSpace(passwordPlano) || passwordPlano.Length < 4)
                throw new ArgumentException("La contraseña debe tener al menos 4 caracteres");

            if (usuarioDAO.ExisteUsername(usuario.Username))
                throw new InvalidOperationException("El nombre de usuario ya esta en uso");

            usuario.FechaIngreso = DateTime.Today;
            usuario.Activo = true;
            usuarioDAO.Crear(usuario, passwordPlano);
        }

        public void EditarUsuario(Usuario usuario)
        {
            ValidarDatosBasicos(usuario);

            if (usuarioDAO.ExisteUsername(usuario.Username, usuario.IdUsuario))
                throw new InvalidOperationException("Otro empleado ya usa ese nombre de usuario");

            //eviatr que el admin se ejecute a si mismo
            if(SesionActual.UsuarioLogueado !=null &&)
                SesionActual.UsuarioLogueado.IdUsuario == usuario.IdUsuario && !usuario.Activo)
            {
                throw new InvalidOperationException("No puedes desactivar tu propio usuario tontito");
            }

            usuarioDAO.ActualizarDatos(usuario);
        }

        public void ActualizarPassword(int idUsuario, string nuevaPassword)
        {
            if (string.IsNullOrWhiteSpace(nuevaPassword) || nuevaPassword.Length < 4)
                throw new ArgumentException("La nueva contraseña debe tener al menos 4 caracteres.");

            usuarioDAO.CambiarPassword(idUsuario, nuevaPassword);
        }

        private void ValidarDatosBasicos(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre) || string.IsNullOrWhiteSpace(usuario.Apellido))
                throw new ArgumentException("Nombre y apellido son obligatorios.");

            if (string.IsNullOrWhiteSpace(usuario.Username))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            if (usuario.RolId <= 0)
                throw new ArgumentException("Debes asignar un rol válido.");
        }
    }
}
