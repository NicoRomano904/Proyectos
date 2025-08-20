using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trabajo_Practico_2.CD;
using Trabajo_Practico_2.CL;

using System.Data.SqlClient;


namespace Trabajo_Practico_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        conect con = new conect();
       

        private void button1_Click(object sender, EventArgs e)
        {
            producto producto = new producto();
            producto.Nombre = textBox1.Text;
            producto.Precio = Convert.ToDecimal(textBox2.Text);
            producto.Cantidad = Convert.ToInt32(textBox3.Text);

            producto.AgregarProductos(producto);
            CargarProductos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void CargarProductos()
        {
            SqlConnection Conexion = new SqlConnection("server=localhost;database=Panaderia;integrated security=true");
            string consulta = "SELECT * FROM productos";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, Conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;
           
        }

        private void Form1_Load(object sender, EventArgs e)
         {
            SqlConnection Conexion = new SqlConnection("server=localhost;database=Panaderia;integrated security=true");
            string consulta = "SELECT * FROM productos";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, Conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;


        }
    }
}