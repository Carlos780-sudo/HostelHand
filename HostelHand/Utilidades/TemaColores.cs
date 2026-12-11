using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Utilidades
{
    public static class TemaColores
    {
        // Fondos principales (Negro carbón del fondo del logo)
        public static readonly Color FondoOscuro = Color.FromArgb(22, 22, 22);
        public static readonly Color PanelSecundario = Color.FromArgb(34, 34, 34);

        // Acento corporativo (Naranja principal y tono cálido secundario)
        public static readonly Color NaranjaPrincipal = Color.FromArgb(242, 92, 25);
        public static readonly Color NaranjaHover = Color.FromArgb(255, 112, 48);

        // Textos y superficies claras
        public static readonly Color BlancoTexto = Color.FromArgb(245, 245, 245);
        public static readonly Color GrisTextoSecundario = Color.FromArgb(170, 170, 170);
        public static readonly Color SuperficieClara = Color.White;
    }
}
