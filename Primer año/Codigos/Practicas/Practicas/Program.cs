using System.Collections;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string art;
        double precioart, contador;
        contador = 0;
        int cantidadart;
        for (int i = 1; i < 4; i++)
        {
            Console.WriteLine($"ingrese su articulo{i}: ");
            art = Console.ReadLine();
            Console.WriteLine("ingrese el precio del articulo: ");
            precioart = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad que lleva el cliente: ");
            cantidadart = Convert.ToInt32(Console.ReadLine());
            contador += (precioart * cantidadart);
            Console.ReadKey();
        }
        Console.WriteLine($"el total a abonar es {contador}");
        Console.ReadKey();
    }
}