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
    public partial class Registro_Emp : Form
    {
        public Registro_Emp()
        {
            InitializeComponent();
        }

        

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
          
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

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
            if(textBox1.Text == null || textBox2.Text == null || textBox3.Text == null || textBox4.Text == null)
            {
                MessageBox.Show("Faltan datos por ingresar.");
            }
            else 
            { 
                reg_emp regEmp = new reg_emp();
                regEmp.Nom_emp = textBox1.Text;
                regEmp.RegMail_emp = textBox2.Text;
                regEmp.RegMailConf_emp = textBox3.Text;
                regEmp.DNI_emp1 = Convert.ToInt32(textBox4.Text);
    
                regEmp.regEmpDat(regEmp);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form call = new Ingreso_Empleado();
            call.Show();
        }
    }
}
