using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CL;

namespace WindowsFormsApp1.CD
{
    internal class interfaz
    {
        string sqlconect = "server=localhost; database=parcial; integrated security = true";

        public int Id_prod {  get; set; }
        public string Nombre { get; set; }
        public int Stock { get; set; }
        public double precio { get; set; }

        public int guardador { get; set; }

        public DataTable Mostrar()
        {
            SqlConnection conexion = new SqlConnection(sqlconect);
            conexion.Open();
            string cadena = "SELECT * FROM producto";
            SqlCommand query = new SqlCommand(cadena, conexion);
            SqlDataReader registro;
            DataTable tabla = new DataTable();
            registro = query.ExecuteReader();
            tabla.Load(registro);
            conexion.Close();
            return tabla;
        }

        public void agregar(interfaz inter)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);

            string cadena = "INSERT INTO producto(nombre, stock, precio) VALUES ('" + inter.Nombre + "','" + inter.Stock + "','" + inter.precio + "')";

            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);

            comando.ExecuteNonQuery();

            MessageBox.Show("Los datos se guardaron correctamente");
            Conexion.Close();
        }

        public void eliminar(interfaz inter)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);

            string cadena = "DELETE FROM producto WHERE id_producto = '" + inter.Id_prod + "' AND nombre = '" + inter.Nombre + "'";

            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);

            comando.ExecuteNonQuery();

            MessageBox.Show("Se elimino correctamente el producto.");
            Conexion.Close();
        }

        public void sumStock(interfaz inter)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);

            string cadena = "UPDATE producto SET stock = '" + inter.Stock + "' WHERE nombre = '" + inter.Nombre + "'";

            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);

            comando.ExecuteNonQuery();

            MessageBox.Show("Se modifico el stock correctamente.");
            Conexion.Close();
        }

        public void modPrecio(interfaz inter)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);

            string cadena = "UPDATE producto SET precio = '" + inter.precio + "' WHERE nombre = '" + inter.Nombre + "'";

            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);

            comando.ExecuteNonQuery();

            MessageBox.Show("Se modifico el precio correctamente.");
            Conexion.Close();
        }

        public int ObtenerStock(string nombreProducto)
        {
            int stock = 0;

            SqlConnection Conexion = new SqlConnection(sqlconect);
            string cadena = "SELECT stock FROM producto WHERE nombre = @nombre";
            SqlCommand comando = new SqlCommand(cadena, Conexion);
            comando.Parameters.AddWithValue("@nombre", nombreProducto);

            Conexion.Open();
            object result = comando.ExecuteScalar();
            if (result != null)
            {
                stock = Convert.ToInt32(result);
            }
            Conexion.Close();
            
            return stock;
        }

        public void ReducirStock(string nombreProducto, int cantidad)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);
            string cadena = "UPDATE producto SET stock = stock - @cantidad WHERE nombre = @nombre AND stock  >=@cantidad";
            SqlCommand comando = new SqlCommand(cadena, Conexion);
            comando.Parameters.AddWithValue("@cantidad", cantidad);
            comando.Parameters.AddWithValue("@nombre", nombreProducto);

            Conexion.Open();
            int rowsAffected = comando.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                //MessageBox.Show("Stock actualizado correctamente.");
            }
            else
            {
                MessageBox.Show("No hay suficiente stock de este producto.");
            }
            Conexion.Close();
        }

        public void cancelarCompra(string nombreProducto)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);
            string cadena = "UPDATE producto SET stock = stock + 1 WHERE nombre = @nombre";
            SqlCommand comando = new SqlCommand(cadena, Conexion);
            comando.Parameters.AddWithValue("@nombre", nombreProducto);

            Conexion.Open();
            int productoAfectado = comando.ExecuteNonQuery();
            if (productoAfectado > 0)
            {
                //MessageBox.Show("Stock actualizado correctamente.");
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el stock.");
            }
            Conexion.Close();
        }

    }
}
