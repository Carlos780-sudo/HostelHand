using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Modelos
{
    public class CategoriaProducto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public override string ToString() => Nombre;
    }
}
