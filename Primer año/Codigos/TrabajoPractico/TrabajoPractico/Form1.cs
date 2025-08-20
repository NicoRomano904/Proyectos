using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabajoPractico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Ej1_Click(object sender, EventArgs e)
        {
            Form call = new Ejercicio_1();
            call.Show();
        }

        private void Ej2_Click(object sender, EventArgs e)
        {
            Form call = new Ejercicio_2();
            call.Show();
        }

        private void Ej3_Click(object sender, EventArgs e)
        {
            Form call = new Ejercicio_3();
            call.Show();
        }

        private void Ej4_Click(object sender, EventArgs e)
        {
            Form call = new Ejercicio_4();
            call.Show();
        }

        private void Ej5_Click(object sender, EventArgs e)
        {
            Form call = new Ejercicio_5();
            call.Show();
        }
    }
}
