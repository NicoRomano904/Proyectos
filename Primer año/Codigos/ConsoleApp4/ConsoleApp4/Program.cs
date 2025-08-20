using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace Matriz
{
    class Matriz
    {
        public int aux;
        public int[,] mat;
        public void Ingresar()
        {
            mat = new int[3, 4]; //[i, j]
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write("Ingrese posicion [" + (i + 1) + "," + (j + 1) + "]: ");
                    mat[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            aux = mat[0, 0] * mat[1, 1];
            
        }
        public void Imprimir()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(mat[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine(aux);
            Console.ReadKey();

        }

        static void Main(string[] args)
        {
            Matriz ma = new Matriz();
            ma.Ingresar();
            ma.Imprimir();
        }
    }
}