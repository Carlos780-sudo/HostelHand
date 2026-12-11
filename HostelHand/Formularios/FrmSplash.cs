using HostelHand.Datos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HostelHand.Formularios
{
    public partial class FrmSplash : Form
    {
        // constantes fijas
        private readonly Timer timerAnimacion = new Timer();
        private int AnchoMaximoBarra => this.ClientSize.Width;
        private int contadorPuntos = 0;
        private int ticksPuntos = 0;

        public FrmSplash()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Evita parpadeos en la barra
            ConfigurarAnimacion();
        }

        private void ConfigurarAnimacion()
        {
            int altoBarra = 6;

            // Anclar la barra pegada al borde izquierdo (0) y al borde inferior exacto de la ventana
            pnlBarraNaranja.Width = 0;
            pnlBarraNaranja.Height = altoBarra;
            pnlBarraNaranja.Location = new Point(0, this.ClientSize.Height - altoBarra);
            pnlBarraNaranja.BackColor = Color.FromArgb(242, 92, 25);

            // Colocar el texto justo encima de la barra, con un margen limpio de 15 px a la izquierda
            lblEstado.Location = new Point(15, pnlBarraNaranja.Top - lblEstado.Height - 8);

            timerAnimacion.Interval = 25;
            timerAnimacion.Tick += TimerAnimacion_Tick;
        }

        private void TimerAnimacion_Tick(object sender, EventArgs e)
        {
            // 1. Avance continuo de la línea naranja y reinicio a 0
            pnlBarraNaranja.Width += 10;
            if (pnlBarraNaranja.Width >= AnchoMaximoBarra)
            {
                pnlBarraNaranja.Width = 0;
            }

            // 2. Animación secuencial de los 3 puntos cada ~350 ms (14 ticks * 25 ms)
            ticksPuntos++;
            if (ticksPuntos >= 14)
            {
                ticksPuntos = 0;
                contadorPuntos = (contadorPuntos + 1) % 4; // Cicla 0, 1, 2, 3
                lblEstado.Text = "Conectando al servidor" + new string('.', contadorPuntos);
            }
        }

        private async void FrmSplash_Shown(object sender, EventArgs e)
        {
            timerAnimacion.Start();

            // Ejecuta la prueba de conexión a MySQL en segundo plano
            bool conectado = await Task.Run(() => ProbarConexionMySQL());

            timerAnimacion.Stop();

            if (!conectado)
            {
                lblEstado.ForeColor = Color.Crimson;
                lblEstado.Text = "Error al conectar con el servidor.";
                MessageBox.Show(
                    "No se pudo conectar con la base de datos MySQL.\nVerifica que el servicio esté activo.",
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // Estado final: línea llena, texto "Conectado" y pausa de 3 segundos
            pnlBarraNaranja.Width = AnchoMaximoBarra;
            lblEstado.Text = "Conectado";

            await Task.Delay(3000);

            FrmLogin login = new FrmLogin();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
            this.Hide();
        }

        private bool ProbarConexionMySQL()
        {
            try
            {
                using (MySqlConnection conn = ConexionDB.ObtenerConexion())
                {
                    conn.Open();
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        private void FrmSplash_Load_1(object sender, EventArgs e)
        {

        }
    }
}
