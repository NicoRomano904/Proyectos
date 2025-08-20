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
    public partial class Ejercicio_5 : Form
    {
        public Ejercicio_5()
        {
            InitializeComponent();
        }

        private void cargaA_Click(object sender, EventArgs e)
        {
            if (notasA.Items.Count < 5)
            {
                notasA.Items.Add(notA.Text);
                notA.Clear();
                notA.Focus();
            }
            else
            {
                MessageBox.Show("Notas ya cargadas.");
            }
        }

        private void cargaB_Click(object sender, EventArgs e)
        {
            if (notasB.Items.Count < 5)
            {
                notasB.Items.Add(notB.Text);
                notB.Clear();
                notB.Focus();
            }
            else
            {
                MessageBox.Show("Notas ya cargadas.");
            }
        }

        private void promNot_Click(object sender, EventArgs e)
        {
            double promA = 0, promB = 0, sumA = 0, sumB = 0;

            if (notasB.Items.Count == 5 && notasA.Items.Count == 5)
            {
                for (int i = 0; i < notasA.Items.Count; i++)
                {
                    string valor = notasA.Items[i].ToString();
                    double num = Convert.ToDouble(valor);

                    sumA += num;
                }

                for (int i = 0;i < notasB.Items.Count; i++)
                {
                    string valor = notasB.Items[i].ToString();
                    double num = Convert.ToDouble(valor);

                    sumB += num;
                }

                promA = sumA / 5;
                promB = sumB / 5;

                if(promA > promB)
                {
                    prom.Text = "A";
                }   
                else
                {
                    prom.Text= "B";
                }
            }
        }

        private void notA_TextChanged(object sender, EventArgs e)
        {

        }

        private void notasA_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void notB_TextChanged(object sender, EventArgs e)
        {

        }

        private void notasB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void prom_TextChanged(object sender, EventArgs e)
        {

        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            Form call = new Form();
            this.Close();
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            notasA.Items.Clear();
            notasB.Items.Clear();
            prom.Clear();
        }
    }
}
