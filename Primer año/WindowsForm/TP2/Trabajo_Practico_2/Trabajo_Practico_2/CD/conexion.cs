using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trabajo_Practico_2.CL;

namespace Trabajo_Practico_2.CD
{
    internal class conect
    {

        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        public void agregar(conect produc)
        {
            SqlConnection Conexion = new SqlConnection("server=localhost;database=Panaderia;integrated security = true");

            string cadena = "INSERT INTO productos (nombre, precio, cantidad) VALUES(@nombre, @precio, @cantidad)";

            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);
            comando.Parameters.AddWithValue("@nombre", produc.Nombre);
            comando.Parameters.AddWithValue("@precio", produc.Precio);
            comando.Parameters.AddWithValue("@cantidad", produc.Cantidad);

            
            comando.ExecuteNonQuery();

            //MessageBox.Show("Los datos se guardaron correctamente ");
        }
    }
}
