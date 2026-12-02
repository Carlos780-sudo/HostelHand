using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Modelos
{
    public static class SesionActual
    {
        public static Usuario UsuarioLogueado { get; set; }

        public static bool EsAdmin =>
            UsuarioLogueado != null && UsuarioLogueado.NombreRol.Equals("Administrador", System.StringComparison.OrdinalIgnoreCase);
    }
}
