using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Modelos
{
    //clase para demuestra en el repositorio de git
        public class Mesa
        {
            public int Id { get; set; }
            public int NumeroMesa { get; set; }
            public string Estado { get; set; } // Libre | Ocupada | Reservada
        }
}
