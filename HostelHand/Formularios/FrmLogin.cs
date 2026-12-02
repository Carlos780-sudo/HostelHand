using HostelHand.Datos;
using HostelHand.Modelos;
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

namespace HostelHand
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            if (user != null)
            {
                SesionActual.UsuarioLogueado = user;

                FrmPrincipal principal = new FrmPrincipal();
                principal.FormClosed += (s, args) => this.Close();
                principal.Show();
                this.Hide();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            try
            {
                using (MySqlConnection conn = ConexionDB.ObtenerConexion())
                {
                    conn.Open();
                    MessageBox.Show("Conexion exitosa a base de datos", "Estado BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message, "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
