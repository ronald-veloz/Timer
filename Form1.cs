using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        private int restante = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void lblTiempo_Click(object sender, EventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            
            if (int.TryParse(txtSegundos.Text, out int segundos)&& segundos > 0)
            {
                lblTiempo.ForeColor = Color.Turquoise;
                restante = segundos;
                lblTiempo.Text = restante.ToString();
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido de segundos.");
            }
        }
        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // Pausa el reloj
        }

        // Se ejecuta cada segundo (Interval = 1000)
        private void timer1_Tick(object sender, EventArgs e)
        {
            restante--;
            lblTiempo.Text = restante.ToString();
            
            if (restante <= 3)
            {
                lblTiempo.ForeColor = Color.Red;
            }
            if (restante == 0)
            {
                timer1.Stop(); // Evita que baje a negativos
                MessageBox.Show("¡Tiempo!");
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            restante = 10;
            txtSegundos.Text = "10";
            lblTiempo.Text = restante.ToString();
            lblTiempo.ForeColor = Color.Turquoise;
        }
    }
}
