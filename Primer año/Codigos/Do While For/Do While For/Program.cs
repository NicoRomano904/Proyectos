using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DoWhileFor;

public static class Program
{
    public static void Main()
    {
        int opc, resp = 1, n, m;

        do
        {
            Console.WriteLine("Menu: Clase Do, While y For");
            Console.WriteLine("----------------------------");
            Console.WriteLine("\t1. Ciclo while.");
            Console.WriteLine("\t2. Ciclo do.");
            Console.WriteLine("\t3. Ciclo for.");

            Console.Write("\nIngrese opcion deseada: ");
            opc = Convert.ToInt32(Console.ReadLine());

            switch (opc)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Ejercicio 1:\n\tDiseñar un algoritmo que muestre por pantalla la tabla de multiplicación del número que ingrese el usuario. Para definir hasta que enumero desea que muestre la tabla de multiplicación, también deberá ingresar este valor. La tabla de multiplicación a mostrar debe empezar en la multiplicación por 1. \n");
                    Console.Write("Ingrese numero: ");
                    n = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Ingrese hasta que tabla desea visualizar: ");
                    m = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("");
                    int t = 1;

                    while (t <= m)
                    {
                        int mul = n * t;
                        Console.WriteLine($"\t{n} x {t} = {mul}");
                        t = t + 1;

                    } 

                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("Ejercicio 2:\n\tDiseñar un algoritmo que muestre por pantalla la tabla de multiplicación del número que ingrese el usuario. Para definir hasta que enumero desea que muestre la tabla de multiplicación, también deberá ingresar este valor. La tabla de multiplicación a mostrar debe empezar en la multiplicación por 1. \n");
                    Console.Write("Ingrese numero: ");
                    n = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Ingrese hasta que tabla desea visualizar: ");
                    m = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("");
                    int t1 = 1;

                    do{
                        int mul1 = n * t1;
                        Console.WriteLine($"\t{n} x {t1} = {mul1}");
                        t1 = t1 + 1;
                      
                    }while (t1 <= m);
                    break;

                case 3:
                    Console.Clear();
                    Console.WriteLine("Ejercicio 3: \n\tDiseñar un algoritmo que realice el promedio de 4 números. Los números podrán ser decimales y serán ingresados en pantalla por el usuario");
                    Console.WriteLine("");
                    double prom, Guardador = 0;

                    for (int i = 0; i < 4; i++)
                    {
                        Console.Write($"Ingrese nota {i+1}: ");
                        double nota = Convert.ToDouble(Console.ReadLine());

                        prom = nota/4;
                        Guardador = Guardador + prom;
                    }

                    Console.WriteLine($"El promedio es: {Guardador}");
                    break;

                default:
                    Console.WriteLine("Error, ingrese numero valido.");
                    break;
            }
            Console.Write("\n\nIngrese algun numero para volver al programa, sino ingrese 0 para cerrar el programa: ");
            resp = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
        } while (resp != 0);
    }
}