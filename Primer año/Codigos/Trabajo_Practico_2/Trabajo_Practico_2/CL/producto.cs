using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trabajo_Practico_2.CD;


namespace Trabajo_Practico_2.CL
{
    internal class producto
    {
        private int id;
        private string nombre;
        private decimal precio;
        private int cantidad;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public decimal Precio { get => precio; set => precio = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }

        public void AgregarProductos(producto prod)
        {
            conect prodL = new conect();
            prodL.Nombre = prod.Nombre;
            prodL.Precio = prod.Precio;
            prodL.Cantidad = prod.Cantidad;

            prodL.agregar(prodL);
        }
    }
}
