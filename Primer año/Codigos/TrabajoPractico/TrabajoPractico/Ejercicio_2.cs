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
    public partial class Ejercicio_2 : Form
    {
        public Ejercicio_2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double n1, n2, n3, n4, sumTotal, p;

            n1 = Convert.ToDouble(num1.Text);
            n2 = Convert.ToDouble(num2.Text);
            n3 = Convert.ToDouble(num3.Text);
            n4 = Convert.ToDouble(num4.Text);

            sumTotal = n1 + n2 + n3 + n4;
            p = sumTotal / 4;

            sumT.Text = sumTotal.ToString();
            Prom.Text = p.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form call = new Form();
            this.Close();
        }
    }
}
