using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Numerics;

namespace Vectores
{
    public class Burbuja
    {
        public int[] vector;

        public void Cargar()
        {
            Console.WriteLine("Metodo burbuja.");
            Console.Write("Ingrese longitud del vector: ");
            int log = Convert.ToInt32(Console.ReadLine());

            vector = new int[log];

            for (int i = 0; i < vector.Length; i++) 
            {
                Console.Write($"Ingrese elemento {i + 1}: ");
                vector[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("\nEl vector es: ");
            for (int i = 0; i < vector.Length; i++)
            {
                Console.Write(vector[i] + "\t");
            }
        }
        public void MetodoBurbuja()
        {
            int aux;
            for (int i = 0; i < vector.Length; i++)
            {
                for (int j = vector.Length - 1; j > i; j--)
                {
                    if (vector[j - 1] > vector[j])
                    {
                        aux = vector[j - 1];
                        vector[j - 1] = vector[j];
                        vector[j] = aux;
                    }
                }
            }
        }

        public void Imprimir()
        {
            Console.WriteLine("\nVector ordenado en forma ascendente");
            for (int i = 0; i < vector.Length; i++)
            {
                Console.Write(vector[i] + "\t");
            }
            Console.ReadKey();
        }
    }

    internal class Principal
    {
        public static void Main(string[] args)
        {
            Burbuja pv = new Burbuja();
            pv.Cargar();
            pv.MetodoBurbuja();
            pv.Imprimir();
        }
    }
}