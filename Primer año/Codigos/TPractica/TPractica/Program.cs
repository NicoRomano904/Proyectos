using System;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using System.Diagnostics;

namespace Practicas
{
    public static class Program
    {
        public static void Main()
        {
            int opcn, resp;
              do {
                  //MENU  
                  Console.WriteLine("CLASES DE PROGRAMACION - Practicas Unidad 1");
                  Console.WriteLine("");

                  Console.WriteLine("\t1.- Clase 3 - Practica");
                  Console.WriteLine("\t2.- Clase 4 - Teoria");
                  Console.WriteLine("\t3.- Clase 4 - Practica");
                  Console.WriteLine("\t4.- Clase 5 - Teoria");
                  Console.WriteLine("\t5.- Clase 5 - Practica");
                  Console.WriteLine("\t6.- Clase 6");
                  Console.WriteLine("\t7.- Clase 7");
                  Console.WriteLine("\n");

                  //OPCIONES
                  Console.Write("Seleccione la opcion deseada, ingrese 0 para cerrar el programa: ");
                  opcn = Convert.ToInt32(Console.ReadLine());

                  //CASE
                  switch (opcn)
                  {
                      case 1:
                          Console.Clear();
                          Console.WriteLine("Clase 3 - Practica");
                          Console.WriteLine("Ejercicio 1: ");

                          Console.WriteLine("Este");
                          Console.WriteLine("Es");
                          Console.WriteLine("Un");
                          Console.WriteLine("Mensaje");

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 2: ");
                          Console.WriteLine("La fecha actual es: El resultado de la suma de dos numeros es: El resultado de la potencia es:");

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 3: ");
                          Console.WriteLine("");

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 4: ");
                          Console.WriteLine("Alfredo Nicolas Romano");

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 5: ");
                          Console.WriteLine("Salto de\nlinea.");

                          break;

                      case 2:
                          Console.Clear();

                          Console.WriteLine("Clase 4 - Teoria");
                          Console.WriteLine("Ejercicio 1: ");

                          Console.Write("Ingrese numero a: ");
                          int a = Convert.ToInt32(Console.ReadLine());
                          Console.Write("Ingrese numero b: ");
                          int b = Convert.ToInt32(Console.ReadLine());

                          Console.WriteLine($"El valor ingresado en a es: {a}\nEl valor ingresado a b es: {b}");
                          //Console.WriteLine("El valor ingresado en a es: "+a+"\nEl valor ingresado a b es: "+b);

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 2: ");
                          Console.Write("Ingrese primer numero: ");
                          int a1 = Convert.ToInt32(Console.ReadLine());
                          Console.Write("Ingrese segundo numero: ");
                          int b1 = Convert.ToInt32(Console.ReadLine());

                          int c = a1 + b1;

                          Console.WriteLine($"La suma de {a1} y {b1} es: {c}");

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 3: ");
                          Console.Write("Ingrese cantidad de angulos de la primera puerta: ");
                          int med1 = Convert.ToInt32(Console.ReadLine());
                          Console.Write("Ingrese cantidad de angulos de la segunda puerta: ");
                          int med2 = Convert.ToInt32(Console.ReadLine());
                          Console.Write("Ingrese cantidad de angulos de la tercera puerta: ");
                          int med3 = Convert.ToInt32(Console.ReadLine());

                          double prom1 = (med1 +  med2 + med3)/3;

                          Console.WriteLine("El numero mas acertado para las mediciones es: " + prom1);

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 4: ");
                          Console.Write("Ingrese valor de la comida: ");
                          int vC = Convert.ToInt32(Console.ReadLine());
                          Console.Write("Ingrese recargo de cubiertos (a modo de porcentaje): "); 
                          double rC = Convert.ToDouble(Console.ReadLine());
                          Console.Write("Ingrese un porcentaje de propina: ");
                          double pP = Convert.ToDouble(Console.ReadLine());

                          double Tot1 = vC + (rC*vC/100) + (pP*vC/100);

                          Console.WriteLine("El total a pagar es: " + Tot1);

                          Console.WriteLine("");

                          Console.WriteLine("Ejercicio 5: ");

                          break;

                      default:
                          Console.WriteLine("Error, ingrese numero valido.\n");
                          break;

                  }
                  Console.Write("Ingrese un numero para continuar usando, caso contrario ingrese 0 para cerrar el programa: "); 
                  resp = Convert.ToInt32(Console.ReadLine());
                  Console.Clear();

              } while (resp != 0); 
        }
    }
}