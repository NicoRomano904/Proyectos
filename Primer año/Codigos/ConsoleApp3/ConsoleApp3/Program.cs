using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Numerics;

namespace TP //Inicio de POO
{
    internal class Principal //Interno del programa (Usualmente es para el Main)
    {
        static void Main()
        {
            Constructores constructores = new Constructores();
            constructores.Menu();
        }
    }

    public class Constructores //Aca empieza la postinha
    {
        public int opc, resp, log = 0; //Variables globales 

        public struct Datos //Estructura de datos
        {
            public string nombre;
            public int edad;
            public double medida;

            public Fecha fe;

            public struct Fecha
            {
                public int dia;
                public int mes;
                public int anio;
            }
        }

        public void Menu()
        {
            Datos[] datos = null;

            do
            {
                Console.WriteLine("Menu");
                Console.WriteLine("\n\t1.- Carga.\n\t2.- Muestra\n\t0.- Cerrar");

                Console.Write("Elija la opcion: ");
                opc = Convert.ToInt32(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        datos = Carga(out log);
                        break;

                    case 2:
                        if (datos != null)
                        {
                            Muestra(datos, log);
                        }
                        else
                        {
                            Console.WriteLine("No hay datos para mostrar.");
                        }
                        break;

                    case 0:
                        Console.Clear();
                        Console.WriteLine("Quiere cerrar el programa? Ingrese 0 si asi lo desea.");
                        int des = Convert.ToInt32(Console.ReadLine());

                        if (des == 0)
                        {
                            resp = 0;
                        }
                        Console.Clear();
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta, presione una tecla para volver.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
                Console.Write("Ingrese una numero para volver al programa, sino ingrese 0 para cerrar: ");
                resp = Convert.ToInt32(Console.ReadLine());
                Console.Clear();
            } while (resp != 0);
        }

        public static Datos[] Carga(out int log)
        {
            Console.Clear();
            Console.Write("Cuantas personas estan en el hospital: ");
            log = Convert.ToInt32(Console.ReadLine());

            Datos[] dat = new Datos[log];

            for (int i = 0; i < log; i++)
            {
                Console.Write("Ingrese nombre del paciente: ");
                dat[i].nombre = Console.ReadLine();

                Console.Write("Ingrese la edad del paciente: ");
                dat[i].edad = Convert.ToInt32(Console.ReadLine());

                Console.Write("Ingrese cuanto mide el paciente: ");
                dat[i].medida = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Ingrese fecha de nacimiento. ");
                Console.Write("Dia: ");
                dat[i].fe.dia = Convert.ToInt32(Console.ReadLine());
                Console.Write("Mes: ");
                dat[i].fe.mes = Convert.ToInt32(Console.ReadLine());
                Console.Write("Año: ");
                dat[i].fe.anio = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Presione una tecla para volver al programa.");
            Console.ReadKey();
            Console.Clear();

            return dat;
        }

        public static void Muestra(Datos[] dat, int log)
        {
            Console.Clear();
            for (int i = 0; i < log; i++)
            {
                Console.WriteLine($"Paciente {i + 1}:");
                Console.WriteLine($"Nombre: {dat[i].nombre}");
                Console.WriteLine($"Edad: {dat[i].edad}");
                Console.WriteLine($"Medida: {dat[i].medida}");
                Console.WriteLine($"Fecha de Nacimiento: {dat[i].fe.dia}/{dat[i].fe.mes}/{dat[i].fe.anio}");
                Console.WriteLine();
            }

            Console.WriteLine("Presione una tecla para volver al menu.");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
