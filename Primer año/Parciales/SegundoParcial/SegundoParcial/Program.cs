using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Numerics;
using static Parcial.Constructores;

namespace Parcial
{
    //Declaracion de variables globales
    public class Constructores
    {
        public int opc, log = 0;
        public bool resp = true;
        public string usR = "Usuario123";
        public string conR = "Contraseña";
        public string us;
        public string con;

        public struct Datos
        {                                           
            public int esce;                       // Escenario
            public int Pesce;                     // Peronas que entran en el escenario
            public double tri;                   // Tribunas
            public int es;                      // Estadio
            public double pub;                 // Publico
            public int pubV;                  // Publico VIP
            public double ent;               // Precio Entradas
            public double entV;             // Precio Entradas Vip
            public int esp;                // Espacio disponible
            public double entT;           // Entradas generales y VIP
            public double entTC;         // Entradas VIP
            public double serie;        // Numero de serie de cada compra de boleto
            public double serieV;      // Numero de serie VIP de cada compra de boleto

            public Fechas fe;

            public struct Fechas
            {
                public int dia;
                public int mes;
                public int anio;
            }
        }

        //MENU
        public static void Menu()
        {
            Console.WriteLine("¡Instrucciones de uso!\n\nEl programa es de uso simple, se ingresan variables enteras, al lado tiene las opciones que están disponibles en el programa, lo ideal de su uso es que primero se ingresen los datos (1.-) para que tenga un funcionamiento correcto y evitar posibles problemas.\n¡Gracias por su atencion!\n\n");
            Console.Write("Presione cualquier tecla para continuar. . .");
            Console.ReadKey();
            Console.Clear();

            Constructores Cons = new Constructores();
            Datos[] datos = null;                       // Inicializa el arreglo datos
            Boletos boleto = new Boletos();

            while (Cons.resp)
            {
                Console.WriteLine("Sistema de conciertos.\n");
                Console.WriteLine("\t1.- Carga de datos.");
                Console.WriteLine("\t2.- Muestra de datos.");
                Console.WriteLine("\t3.- Verificacion de compra.");
                Console.WriteLine("\t0.- Cerrar programa.");
                Console.Write("\nIngrese opcion deseada: ");
                Cons.opc = Convert.ToInt32(Console.ReadLine());

                switch (Cons.opc)
                {
                    case 1:
                        datos = Carga(out Cons.log);
                        break;

                    case 2:
                        Muestra(datos, Cons.log);
                        break;

                    case 3:
                        Console.Clear();

                        Console.WriteLine("Verificación de compra.\n");
                        Console.Write("Ingrese el número de compra: ");
                        int numCompra = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Ingrese el tipo de entrada (VIP o General): ");
                        string tipoEntrada = Console.ReadLine();

                        Console.Clear();
                        Boletos.MostrarInfoBoleto(numCompra, tipoEntrada, ConvertToTwoDimensionalArray(datos));
            
                        Console.Clear();
                        break;

                    case 0:
                        Console.Clear();
                        Console.WriteLine("Cerrar programa.\n");
                        Console.Write("Si desea salir del programa, ingrese 0, caso contrario, ingrese cualquier otro numero: ");
                        int des = Convert.ToInt32(Console.ReadLine());
                        if (des == 0)
                        {
                            Cons.resp = false;
                        }
                        Console.Clear();
                        break;

                    default:
                        Console.WriteLine("\nOpcion no valida.\n\n");
                        Console.Write("Precione cualquier tecla para volver. . .");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
        }

        //CONVERSOR DE VECTOR A MATRIZ
        public static Datos[,] ConvertToTwoDimensionalArray(Datos[] datos)
        {
            Datos[,] array2D = new Datos[datos.Length, 1];
            for (int i = 0; i < datos.Length; i++)
            {
                array2D[i, 0] = datos[i];
            }
            return array2D;
        }

        //CARGA Y CALCULO DE DATOS
        public static Datos[] Carga(out int log)
        {
            Console.Clear();
            Console.WriteLine("Carga de datos.\n");

            Console.Write("Ingrese cantidad de estadios: ");
            log = Convert.ToInt32(Console.ReadLine());

            Datos[] datos = new Datos[log];

            //Inicializacion del Vector
            for (int i = 0; i < log; i++)
            {
                Console.WriteLine($"\nEstadio {i + 1}.");
                Console.Write($"Ingrese cuantos metros cuadrados mide el estadio {i + 1}: ");
                datos[i].es = Convert.ToInt32(Console.ReadLine());
                Console.Write($"Ingrese cuanto porcentaje ocupará el escenario {i + 1}: %");
                datos[i].esce = Convert.ToInt32(Console.ReadLine());

                datos[i].esp = datos[i].es * 4;                                        // Personas que entran en TODO el estadio
                datos[i].tri = datos[i].esp * 0.2;                                    // Personas que entran en el 20% de las tribunas
                datos[i].Pesce = datos[i].es * (datos[i].esce / 100);                // Personas que entran en el escenario
                datos[i].pub = (datos[i].esp - datos[i].tri) - datos[i].Pesce;      // General
                datos[i].esp = datos[i].esp - datos[i].Pesce;                      // General y VIP que entran sin el escenario


                Console.Write("Ingrese precio de las entradas general: $");
                datos[i].ent = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ingrese precio de las entradas VIP: $");
                datos[i].entV = Convert.ToInt32(Console.ReadLine());


                //Boletos comprados
                datos[i].entT = (datos[i].ent + datos[i].entV) * datos[i].esp;
                datos[i].entTC = datos[i].entT * 0.3;

                //Boletos
                datos[i].serieV = datos[i].tri;
                datos[i].serie = datos[i].pub;

                Console.WriteLine();

                Console.WriteLine("Fecha del concierto. ");

                int dia, mes, anio;
                bool fechaRepetida;
                do
                {
                    Console.Write("Ingrese dia: ");
                    dia = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Ingrese mes: ");
                    mes = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Ingrese año: ");
                    anio = Convert.ToInt32(Console.ReadLine());

                    fechaRepetida = false;


                    for (int j = 0; j < i; j++)
                    {
                        if (datos[j].fe.dia == dia && datos[j].fe.mes == mes && datos[j].fe.anio == anio)
                        {
                            fechaRepetida = true;
                            Console.WriteLine("\nLa fecha ingresada ya existe. Ingrese una nueva fecha.\n");
                        }
                    }
                } while (fechaRepetida);

                datos[i].fe.dia = dia;
                datos[i].fe.mes = mes;
                datos[i].fe.anio = anio;
            }

            Console.Write("\nPresione una tecla para volver al menu. . .");

            Console.ReadKey();
            Console.Clear();

            return datos;
        }

        //MUESTRA DE DATOS
        public static void Muestra(Datos[] datos, int log)
        {
            Console.Clear();
            Console.WriteLine("Muestra de datos.");
            for (int i = 0; i < log; i++)
            {
                Console.WriteLine($"\nEstadio {i + 1}.");
                Console.WriteLine($"Espacio del estadio.\n\tLa gente que entran en el estadio {i + 1} es: {datos[i].esp}");                        // Gente total que entra en el escenario
                Console.WriteLine($"\tLa gente que entran las tribunas del estadio {i + 1}: {datos[i].tri}");                                     // Gente general
                Console.WriteLine($"\tLa gente que entran en la general del estadio {i + 1}: {datos[i].pub}");                                   // Gente VIP
                Console.WriteLine($"\nGanancias del estadio.\n");
                Console.WriteLine($"\tLa ganancia total obtenida de las ventas es: ${datos[i].entT}");
                Console.WriteLine($"\tLa ganancia total obtenida de las VIP es: ${datos[i].entTC}");
                Console.WriteLine($"\nLa fecha del concierto en el estadio {i + 1} es el {datos[i].fe.dia} de {datos[i].fe.mes} del {datos[i].fe.anio}");
            }

            Console.Write("\nPresione una tecla para volver al menu. . .");

            Console.ReadKey();
            Console.Clear();
        }
    }

    //HERENCIA POO, MUESTRA DE BOLETOS
    public class Boletos : Constructores
    {
        public static void MostrarInfoBoleto(int numCompra, string tipoEntrada, Datos[,] datos)
        {
            Console.WriteLine("Información del boleto:");
            bool encontrado = false;

            // Buscar el número de compra en los datos
            for (int i = 0; i < datos.GetLength(0); i++)
            {
                for (int j = 0; j < datos.GetLength(1); j++)
                {
                    if ((numCompra >= 1 && numCompra <= datos[i, j].serieV && tipoEntrada == "VIP") || (numCompra >= 1 && numCompra <= datos[i, j].serie && tipoEntrada == "General"))
                    {
                        // Mostrar el precio de la entrada y si es VIP o General
                        if (tipoEntrada == "VIP")
                        {
                            Console.WriteLine($"Precio: ${datos[i, j].entV} \t Tipo de entrada: VIP");
                        }
                        else if (tipoEntrada == "General")
                        {
                            Console.WriteLine($"Precio: ${datos[i, j].ent} \t Tipo de entrada: General");
                        }
                        else
                        {
                            Console.WriteLine("Tipo de entrada no válido.");
                        }

                        encontrado = true;
                        break; // Salir del bucle interno una vez encontrado
                    }
                }
                if (encontrado)
                {
                    break;    // Salir del bucle externo si se encontró el número de compra
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("Número de compra no encontrado.");
            }

            Console.Write("\nPresione una tecla para volver al menu. . .");

            Console.ReadKey();
        }
    }

    //MAIN
    internal class Principal
    {
        static void Main()
        {
            Constructores cons = new Constructores();

            bool resp = true;
            do
            {
                Console.Clear();
                Console.Write("Ingrese usuario: ");
                cons.us = Console.ReadLine();
                Console.Write("Ingrese contraseña: ");
                cons.con = Console.ReadLine();

                if (cons.us == cons.usR && cons.con == cons.conR)
                {
                    Console.Clear();
                    Constructores.Menu();
                    resp = false;
                }
                else if (cons.us != cons.usR)
                {
                    Console.WriteLine("Usuario incorrecto, vuelva a ingresar.");
                    Console.ReadKey();
                }
                else if (cons.con != cons.conR)
                {
                    Console.WriteLine("Contraseña incorrecta, vuelva a ingresar.");
                    Console.ReadKey();
                }
                else if (cons.con != cons.conR && cons.us != cons.usR)
                {
                    Console.WriteLine("Usuario y contraseña incorrectos, vuelva a ingresar.");
                    Console.ReadKey();
                }
            } while (resp);
        }
    }
}