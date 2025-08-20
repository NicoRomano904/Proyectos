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
    
    public partial class Ejercicio_4 : Form
    {
       
        public Ejercicio_4()
        {
            InitializeComponent();
        }

        private void nEmp_TextChanged(object sender, EventArgs e)
        {

        }

        private void enviado_Click(object sender, EventArgs e)
        {
            sueldos.Items.Add(nEmp.Text);
            nEmp.Clear();
            nEmp.Focus();
        }

        private void sueldos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void mosMid_Click(object sender, EventArgs e)
        {
            int C = 0, cantMid = 0;

            while(C < sueldos.Items.Count)
            {
                string valor = sueldos.Items[C].ToString();
                double num = Convert.ToDouble(valor);

                if (num >= 100 && num <= 300)
                {
                    cantMid++;
                }
                C++;
            }
            mostrar_MID.Text = cantMid.ToString();
        }

        private void mosMay_Click(object sender, EventArgs e)
        {
            int C = 0, cantMay = 0;

            while (C < sueldos.Items.Count)
            {
                string valor = sueldos.Items[C].ToString();
                double num = Convert.ToDouble(valor);

                if (num > 300)
                {
                    cantMay++;
                }
                C++;
            }
            mostrar_MAY.Text = cantMay.ToString();
        }

        private void impTot_Click(object sender, EventArgs e)
        {
            int C = 0;
            double total = 0;

            while (C < sueldos.Items.Count)
            {
                string valor = sueldos.Items[C].ToString();
                double num = Convert.ToDouble(valor);

                total = total + num;

                C++;
            }

            mostrar_Tot.Text = total.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form call = new Form();
            this.Close();
        }
    }
}
