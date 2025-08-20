using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.CD;
using WindowsFormsApp1.CP;

namespace WindowsFormsApp1.CL
{
    internal class inter_cli
    {
        private string nom_prod;
        private double precio;
        private int id, stock;
        private int stockRes;

        public string Nom_prod { get => nom_prod; set => nom_prod = value; }
        public double Precio { get => precio; set => precio = value; }
        public int Id { get => id; set => id = value; }
        public int Stock { get => stock; set => stock = value; }
        

      
        public int ObtenerStock(string nombreProducto)
        {
            interfaz inter = new interfaz();
            return inter.ObtenerStock(nombreProducto);
        }

        public void ReducirStock(string nombreProducto, int cantidad)
        {
            interfaz inter = new interfaz();
            inter.ReducirStock(nombreProducto, cantidad);
        }

        public void cancelar(string nombreProducto)
        {
            interfaz inter = new interfaz();
            inter.cancelarCompra(nombreProducto);
        }

        public DataTable MostrarL()
        {
            interfaz productoD = new interfaz();
            DataTable tabla = new DataTable();
            tabla = productoD.Mostrar();
            return tabla;
        }
    }
}
