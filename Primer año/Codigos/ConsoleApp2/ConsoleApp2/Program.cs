using System;

class Program
{
    static void Main()
    {
        int i, j;
        int[,] numero = new int[3, 3];
        numero[0, 0] = 8;
        numero[0, 1] = 1;
        numero[0, 2] = 5;
        numero[1, 0] = 4;
        numero[1, 1] = 7;
        numero[1, 2] = 3;
        numero[2, 0] = 8;
        numero[2, 1] = 0;
        numero[2, 2] = 2;

        Console.WriteLine("Los elementos de la matriz original son: ");
        for (i = 0; i < 3; i++)
        {
            for (j = 0; j < 3; j++)
            {
                Console.Write(numero[i, j] + " ");
            }
            Console.WriteLine();
        }

        // Crear la matriz transpuesta
        int[,] transpuesta = new int[3, 3];
        for (i = 0; i < 3; i++)
        {
            for (j = 0; j < 3; j++)
            {
                transpuesta[j, i] = numero[i, j];
            }
        }

        Console.WriteLine("Los elementos de la matriz transpuesta son: ");
        for (i = 0; i < 3; i++)
        {
            for (j = 0; j < 3; j++)
            {
                Console.Write(transpuesta[i, j] + " ");
            }
            Console.WriteLine();
        }

        Console.ReadKey();
    }
}
