using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CL;

namespace WindowsFormsApp1.CP
{
    public partial class Interfaz_Empleado : Form
    {
        public Interfaz_Empleado()
        {
            InitializeComponent();
        }

        inter_emp intEmp = new inter_emp();

        private void Interfaz_Empleado_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = intEmp.MostrarL();
        }

        private void CargarProductos()
        {
            SqlConnection Conexion = new SqlConnection("server=localhost;database=parcial;integrated security=true");
            string consulta = "SELECT * FROM producto";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, Conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //intEmp.Id = Convert.ToInt32(textBox1.Text);
            intEmp.Nom_prod = textBox2.Text;
            intEmp.Stock = Convert.ToInt32(textBox3.Text);
            intEmp.Precio = Convert.ToDouble(textBox4.Text);

            intEmp.prod(intEmp);

            limpiar();

            CargarProductos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            intEmp.Id = Convert.ToInt32(textBox1.Text);
            intEmp.Nom_prod = textBox2.Text;
            intEmp.Stock = Convert.ToInt32(textBox3.Text);
            intEmp.Precio = Convert.ToDouble(textBox4.Text);

            intEmp.elim(intEmp);

            limpiar();

            CargarProductos();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            intEmp.Id = Convert.ToInt32(textBox1.Text);
            intEmp.Nom_prod = textBox2.Text;
            intEmp.Stock = Convert.ToInt32(textBox3.Text);
            intEmp.Precio = Convert.ToDouble(textBox4.Text);

            intEmp.sum(intEmp);

            limpiar();

            CargarProductos();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            intEmp.Id = Convert.ToInt32(textBox1.Text);
            intEmp.Nom_prod = textBox2.Text;
            intEmp.Stock = Convert.ToInt32(textBox3.Text);
            intEmp.Precio = Convert.ToDouble(textBox4.Text);

            intEmp.mod(intEmp);

            CargarProductos();
        }

        public void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedCells[0].Value.ToString();
            textBox2.Text = dataGridView1.SelectedCells[1].Value.ToString();
            textBox3.Text = dataGridView1.SelectedCells[2].Value.ToString();
            textBox4.Text = dataGridView1.SelectedCells[3].Value.ToString();
        }

        public void limpiar()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            textBox1.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form call = new Ingreso_Empleado();
            call.Show();
        }
    }
}