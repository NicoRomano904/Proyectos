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
    public partial class Ejercicio_1 : Form
    {
        public Ejercicio_1()
        {
            InitializeComponent();
        }

        private void preArt_TextChanged(object sender, EventArgs e)
        {

        }

        private void cant_TextChanged(object sender, EventArgs e)
        {

        }

        private void Tot_TextChanged(object sender, EventArgs e)
        {

        }

        private void calc_Click(object sender, EventArgs e)
        {
            double n1, n2, r;

            n1 = Convert.ToDouble(preArt.Text);
            n2 = Convert.ToDouble(cant.Text);

            r = n1 * n2;

            Tot.Text = r.ToString();
        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            Form call = new Form();
            this.Close();
        }
    }
}
