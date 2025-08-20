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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1.CP
{
    public partial class Interfaz_Cliente : Form
    {
        public Interfaz_Cliente()
        {
            InitializeComponent();
        }

        inter_cli intCli = new inter_cli();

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

            int stockRestante = intCli.ObtenerStock(textBox2.Text);

            // Comprobamos el stock disponible
            if (stockRestante > 0)
            {
                // Agregar al carrito sin modificar el stock en la base de datos
                listBox1.Items.Add(textBox2.Text + " - Precio: " + Convert.ToDouble(textBox4.Text));

                intCli.ReducirStock(textBox2.Text, 1);
                ActualizarTotal();
            }
            else
            {
                MessageBox.Show("No queda suficiente stock de este producto.");
            }

            CargarProductos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                //Nota: Ayuda de ChatGPT
                // Obtén el texto del producto seleccionado
                string productoSeleccionado = listBox1.SelectedItem.ToString();

                // Extrae el nombre del producto del texto (antes del separador " - Precio:")
                string nombreProducto = productoSeleccionado.Split('-')[0].Trim();

                // Llama al método para actualizar el stock
                inter_cli intCli = new inter_cli();
                intCli.cancelar(nombreProducto);

                // Elimina el elemento seleccionado del listBox1
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);

                ActualizarTotal();
            }
            else
            {
                MessageBox.Show("Selecciona un elemento para eliminar.");
            }
            CargarProductos();
        }

        private void ActualizarTotal()
        {
            double total = 0;

            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                string item = listBox1.Items[i].ToString();

                int index = item.IndexOf("Precio: ");
                if (index != -1)
                {
                    string precioTexto = item.Substring(index + 8); // El +8 es para saltear el "Precio: " y extraer solo la parte del precio
                    if (double.TryParse(precioTexto, out double precio)) //Intenta convertir el precioTexto en double, si funciona sale como precio (Por eso el out)
                    {
                        total += precio;
                    }
                }
            }

            textBox5.Text = total.ToString("F2"); // Mostrar con dos decimales
        }

        private void button4_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Total a pagar: "+ textBox5.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void Interfaz_Cliente_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = intCli.MostrarL();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form call = new Ingreso_Cliente();
            call.Show();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedCells[0].Value.ToString(); //id
            textBox2.Text = dataGridView1.SelectedCells[1].Value.ToString(); //nombre
            textBox3.Text = dataGridView1.SelectedCells[2].Value.ToString(); //stock
            textBox4.Text = dataGridView1.SelectedCells[3].Value.ToString(); //precio
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
