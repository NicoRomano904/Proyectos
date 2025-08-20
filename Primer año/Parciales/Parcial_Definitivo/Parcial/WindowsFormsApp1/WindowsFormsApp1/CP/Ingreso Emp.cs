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
    public partial class Ingreso_Empleado : Form
    {
        public Ingreso_Empleado()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            login_emp log = new login_emp();
            log.Mail_emp = textBox1.Text;
            log.Dni_emp = Convert.ToInt32(textBox2.Text);

            log.logEmpDat(log);

            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form call = new Registro_Emp();
            call.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form call = new Menu();
            call.Show();
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
