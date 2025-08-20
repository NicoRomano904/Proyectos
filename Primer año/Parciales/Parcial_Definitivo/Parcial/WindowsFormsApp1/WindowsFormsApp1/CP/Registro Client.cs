using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CL;

namespace WindowsFormsApp1.CP
{
    public partial class Registro_Client : Form
    {
        public Registro_Client()
        {
            InitializeComponent();
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            reg_cli regCli = new reg_cli();
            regCli.Nom_cli = textBox1.Text;
            regCli.RegMail_cli = textBox2.Text;
            regCli.RegMailConf_cli = textBox3.Text;
            regCli.DNI_cli1 = Convert.ToInt32(textBox4.Text);

            regCli.regCliDat(regCli);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form call = new Ingreso_Cliente();
            call.Show();
        }
    }
}
