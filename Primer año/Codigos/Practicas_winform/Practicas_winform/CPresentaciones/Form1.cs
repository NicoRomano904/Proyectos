using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practicas_winform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Sumar");
            comboBox1.Items.Add("Restar");
            comboBox1.Enabled = false;

            listBox1.Items.Clear();
            listBox1.Items.Add("Multiplicacion");
            listBox1.Items.Add("Divison");
            listBox1.TabIndex = 0;
            listBox1.Enabled = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            double n1, n2;

            double r = 0;
            n1 = Convert.ToDouble(textBox1.Text);
            n2 = Convert.ToDouble(textBox2.Text);

            if(comboBox1.Enabled == true)
            {
                if(comboBox1.SelectedItem.ToString() == "Sumar")
                {
                    r = n1 + n2;
                }
                else
                {
                    r = n1 - n2;
                }
            }

            if(listBox1.Enabled == true)
            {
                if(listBox1.SelectedItem.ToString() == "Multiplicacion")
                {
                    r = n1 * n2;
                }
                else
                {
                    r = n1 / n2;
                }
            }
            MessageBox.Show($"El resultado es: " + r);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked == true)
            {
                comboBox1.Enabled = true;
                listBox1.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                comboBox1.Enabled = false;
                listBox1.Enabled = true;
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        
    }
}
