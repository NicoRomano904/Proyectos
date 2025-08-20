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
    public partial class Ejercicio_3 : Form
    {
        public Ejercicio_3()
        {
            InitializeComponent();
        }

        private void not1_TextChanged(object sender, EventArgs e)
        {

        }

        private void not2_TextChanged(object sender, EventArgs e)
        {

        }

        private void not3_TextChanged(object sender, EventArgs e)
        {

        }

        private void calc_Click(object sender, EventArgs e)
        {
            double n1, n2, n3, p;

            n1 = Convert.ToDouble(not1.Text);
            n2 = Convert.ToDouble(not2.Text);
            n3 = Convert.ToDouble(not3.Text);

            p = (n1 + n2 + n3) / 3;

            prom.Text = p.ToString();

            if(p >= 7)
            {
                cond.Text = "Promocionado";
            }
            else if(p >= 4 && p <= 6)
            {
                cond.Text = "Regular";
            }
            else if(p < 4)
            {
                cond.Text = "Desaprobado";
            }
        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            Form call = new Form();
            this.Close();
        }
    }
}
