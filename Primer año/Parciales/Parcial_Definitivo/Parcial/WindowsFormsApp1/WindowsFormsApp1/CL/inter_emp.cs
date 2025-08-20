using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.CD;

namespace WindowsFormsApp1.CL
{
    internal class inter_emp
    {
        private string nom_prod;
        private double precio; 
        private int id, stock;

        public string Nom_prod { get => nom_prod; set => nom_prod = value; }
        public double Precio { get => precio; set => precio = value; }
        public int Id { get => id; set => id = value; }
        public int Stock { get => stock; set => stock = value; }

        public void prod(inter_emp prodemp)
        {
            interfaz inter = new interfaz();
            inter.Id_prod = prodemp.Id;
            inter.Nombre = prodemp.Nom_prod;
            inter.Stock = prodemp.Stock;
            inter.precio = prodemp.Precio;

            inter.agregar(inter);
        }

        public void elim(inter_emp prodemp)
        {
            interfaz inter = new interfaz();
            inter.Id_prod = prodemp.Id;
            inter.Nombre = prodemp.Nom_prod;
            inter.Stock = prodemp.Stock;
            inter.precio = prodemp.Precio;

            inter.eliminar(inter);
        }

        public void sum(inter_emp prodemp)
        {
            interfaz inter = new interfaz();
            inter.Id_prod = prodemp.Id;
            inter.Nombre = prodemp.Nom_prod;
            inter.Stock = prodemp.Stock;
            inter.precio = prodemp.Precio;

            inter.sumStock(inter);
        }

        public void mod(inter_emp prodemp)
        {
            interfaz inter = new interfaz();
            inter.Id_prod = prodemp.Id;
            inter.Nombre = prodemp.Nom_prod;
            inter.Stock = prodemp.Stock;
            inter.precio = prodemp.Precio;

            inter.modPrecio(inter);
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
