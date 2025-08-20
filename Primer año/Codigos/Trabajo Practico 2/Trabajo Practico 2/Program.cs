using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Numerics;

namespace TP2;

class TP2
{
    public static void Main()
    {
        int opc, resp;
        do
        {
            Console.WriteLine("Trabajo Practico N°2");
            Console.WriteLine("\nIntegrantes:\n\tLiacoplo Geronimo Emiliano\n\tRomano Nicolás Alfredo\n\tLópez Vera María Luciana\n\tCollazos Cortes Maximo\n\tTello Abril María Agostina\n\tLobo Barrera Mia de los Angeles\n\tMoya José Ignacio\n");

            Console.WriteLine("Ejercicios:\n\t1. Problema 1");
            Console.WriteLine("\t2. Problema 2");
            Console.WriteLine("\t3. Problema 3");
            Console.WriteLine("\t4. Problema 4");
            Console.WriteLine("\t5. Problema 5");
            Console.WriteLine("\t6. Problema 6");
            Console.WriteLine("\t7. Problema 7");
            Console.WriteLine("\t8. Problema 8");
            Console.WriteLine("\t9. Problema 9");
            Console.WriteLine("\t10. Problema 10");


            Console.Write("\nIngrese opcion deseada: ");
            opc = Convert.ToInt32(Console.ReadLine());

            switch (opc)
            {
                case 1:
                    P1();
                    break;

                case 2:
                    P2();
                    break;

                case 3:
                    P3();
                    break;

                case 4:
                    P4();
                    break;

                case 5:
                    P5();
                    break;

                case 6:
                    P6();
                    break;

                case 7:
                    P7();
                    break;

                case 8:
                    P8();
                    break;

                case 9:
                    P9();
                    break;

                case 10:
                    P10();
                    break;

                default:
                    Console.WriteLine("Opcion incorrecta.\n");
                    break;
            }
            Console.Write("Ingrese un numero para volver al programa, caso contrario ingrese 0: ");
            resp = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
        } while (resp != 0);
    }

    public static void P1()
    {
        Console.Clear();

        Console.WriteLine("Problema 1: \n\tProgramar una aplicación en C# que permita pedir el ingreso del precio de un artículo y la cantidad que lleva el cliente. Mostrar lo que debe abonar el comprador.\n");

        double precio, cantidad, abono;
        Console.Write("Ingrese precio del articulo a llevar: ");
        precio = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese cantidad a llevar: ");
        cantidad = Convert.ToDouble(Console.ReadLine());

        abono = precio * cantidad;

        Console.WriteLine($"\nLa cantidad a llevar es: {abono}");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P2()
    {
        Console.Clear();

        Console.WriteLine("Problema 2: \n\tRealizar un programa que lea cuatro valores numéricos e informar su suma y promedio.\n");

        double n1, n2, n3, n4, sum, prom;
        Console.Write("Ingrese numero 1: ");
        n1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese numero 2: ");
        n2 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese numero 3: ");
        n3 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese numero 4: ");
        n4 = Convert.ToInt32(Console.ReadLine());

        sum = n1 + n2 + n3 + n4;
        prom = sum / 4;

        Console.WriteLine($"\nLa suma es: {sum}\nSu promedio es: {prom}");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P3()
    {
        Console.Clear();

        Console.WriteLine("Problema 3: \n\tSe ingresan tres notas de un alumno, si el promedio es mayor o igual a siete mostrar un mensaje: Promocionado");

        int n1, n2, n3, prom;
        Console.Write("Ingrese nota 1: ");
        n1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese nota 2: ");
        n2 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese nota 3: ");
        n3 = Convert.ToInt32(Console.ReadLine());

        prom = (n1 + n2 + n3) / 3;
        Console.WriteLine($"\nSu promedio es: {prom}");

        if (prom >= 7) Console.Write("Promocionado.");

        Console.ReadKey();
        Console.Clear();

    }

    public static void P4()
    {
        Console.Clear();

        Console.WriteLine("Problema 4: \n\tSe ingresa por teclado un número positivo de uno o dos dígitos (1..99) mostrar un mensaje indicando si el número tiene uno o dos dígitos.(Tener en cuenta que condición debe cumplirse para tener dos dígitos, un número entero).\n");

        int n1;
        Console.Write("Ingrese numero deseado: ");
        n1 = Convert.ToInt32(Console.ReadLine());

        if (n1 >= 1 && n1 <= 9) Console.WriteLine("El numero ingresado tiene 1 digito.");
        else if (n1 >= 10 && n1 <= 99) Console.WriteLine("El numero ingresado tiene 2 digitos.");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P5()
    {
        Console.Clear();

        Console.WriteLine("Problema 5: \n\tUn postulante a un empleo, realiza un test de capacitación, se obtuvo la siguiente información: cantidad total de preguntas que se le realizaron y la cantidad de preguntas que contestó correctamente. Se pide confeccionar un programa que ingrese los dos datos por teclado e informe el nivel del mismo según el porcentaje de respuestas correctas que ha obtenido, y sabiendo que:\n\t\tNivel máximo: Porcentaje >= 90%.\n\t\tNivel medio: Porcentaje >=75% y < 90%.\n\t\tNivel regular: Porcentaje >= 50% y < 75%.\n\t\tFuera de nivel: Porcentaje < 50%.\n");

        int preg, resC, porc;
        Console.Write("Ingrese cantidad de preguntas realizadas: ");
        preg = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese cantidad de respuestas correctas: ");
        resC = Convert.ToInt32(Console.ReadLine());

        /*
         Ejemplo: 10 preguntas, 7 respuestas correctas: 

             10 __ 100%
             7 -- x
             x = 7*100/10 
         */

        porc = resC * 100 / preg;

        Console.WriteLine($"El porcentaje de respuestas correctas es: {porc}%");

        if (porc >= 90) Console.WriteLine("Nivel maximo.");
        else if (porc >= 75 && porc < 90) Console.WriteLine("Nivel medio.");
        else if (porc >= 50 && porc < 75) Console.WriteLine("Nivel regular");
        else if (porc < 50) Console.WriteLine("Fuera de nivel.");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P6()
    {
        Console.Clear();

        Console.WriteLine("Problema 6: \n\tDe un operario se conoce su sueldo y los años de antigüedad. Se pide confeccionar un programa que lea los datos de entrada e informe:\n\t\ta) Si el sueldo es inferior a 500 y su antigüedad es igual o superior a 10 años, otorgarle un aumento del 20 %, mostrar el sueldo a pagar.\n\t\tb)Si el sueldo es inferior a 500 pero su antigüedad es menor a 10 años, otorgarle un aumento de 5 %.\n\t\tc) Si el sueldo es mayor o igual a 500 mostrar el sueldo en pantalla sin cambios.");

        double sueldo, ant, aum;

        Console.Write("\nIngrese sueldo del operario: ");
        sueldo = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese antiguedad del operario: ");
        ant = Convert.ToDouble(Console.ReadLine());

        if (sueldo < 500 && ant >= 10)
        {
            aum = sueldo + (sueldo * 20 / 100);
            Console.WriteLine($"El sueldo con un aumento del 20% sería: ${aum}");
        }

        /* Ejemplo:
        500 __ 100% 
        x __ 20%

        x = 20 * 500/100%
         */

        else if (sueldo < 500 && ant < 10)
        {
            aum = sueldo + (sueldo * 5 / 100);
            Console.WriteLine($"El sueldo con un aumento del 5% sería: ${aum}");
        }

        else if (sueldo >= 500) Console.WriteLine($"Su sueldo es: ${sueldo}");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P7()
    {
        Console.Clear();

        Console.WriteLine("Problema 7: \n\tEn una empresa trabajan n empleados cuyos sueldos oscilan entre $100 y $500, realizar un programa que lea los sueldos que cobra cada empleado e informe cuántos empleados cobran entre $100 y $300 y cuántos cobran más de $300. Además el programa deberá informar el importe que gasta la empresa en sueldos al personal.");

        int n, sueldo, cont1 = 0, cont2 = 0, gastoTotal = 0, C = 0; 

        Console.Write("\nIngrese el número de empleados: ");
        n = Convert.ToInt32(Console.ReadLine());

        while (C < n)
        {
            Console.Write($"Ingrese el sueldo del empleado {C + 1}: ");
            sueldo = Convert.ToInt32(Console.ReadLine());

            if (sueldo >= 100 && sueldo <= 300)
            {
                cont1++;
            }
            else if (sueldo > 300)
            {
                cont2++;
            }

            gastoTotal += sueldo; 

            C++; 
        }

        Console.WriteLine($"\nCantidad de empleados con sueldo entre $100 y $300: {cont1}");
        Console.WriteLine($"Cantidad de empleados con sueldo más de $300: {cont2}");
        Console.WriteLine($"Importe total que gasta la empresa en sueldos al personal: ${gastoTotal}");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P8()
    {
        Console.Clear();

        Console.WriteLine("Problema 8: \n\tSe cuenta con la siguiente información: Las edades de 50 estudiantes del turno mañana. Las edades de 60 estudiantes del turno tarde. Las edades de 110 estudiantes del turno noche. Las edades de cada estudiante deben ingresarse por teclado.\n\t\ta) Obtener el promedio de las edades de cada turno (tres promedios)\n\t\tb) Imprimir dichos promedios (promedio de cada turno)\n\t\tc) Mostrar por pantalla un mensaje que indique cual de los tres turnos tiene un promedio de edades menor.\n");

        int EM = 50, ET = 60, EN = 110, AEM = 0, AET = 0, AEN = 0, sumEM = 0, sumET = 0, sumEN = 0;
        double promM, promT, promN;

        for(int i = 0; i < EM; i++)
        {
            Console.Write($"Ingrese la edad del estudiante {i + 1} del turno mañana: ");
            AEM = Convert.ToInt32(Console.ReadLine());
            sumEM = sumEM + AEM;
        }

        for (int i = 0; i < ET; i++)
        {
            Console.Write($"Ingrese la edad del estudiante {i + 1} del turno tarde: ");
            AET = Convert.ToInt32(Console.ReadLine());
            sumET = sumET + AET;
        }

        for (int i = 0; i < EN; i++)
        {
            Console.Write($"Ingrese la edad del estudiante {i + 1} del turno noche: ");
            AEN = Convert.ToInt32(Console.ReadLine());
            sumEN = sumEN + AEN;
        }

        promM = sumEM / EM;
        promT = sumET / ET;
        promN = sumEN / EN;

        Console.WriteLine($"\nPromedio de edades del turno mañana: {promM}");
        Console.WriteLine($"Promedio de edades del turno tarde: {promT}");
        Console.WriteLine($"Promedio de edades del turno noche: {promN}");

        if (promM < promT && promM < promN)
        {
            Console.WriteLine("El turno mañana tiene el promedio de edades más bajo.");
        }
        else if (promT < promM && promT < promN)
        {
            Console.WriteLine("El turno tarde tiene el promedio de edades más bajo.");
        }
        else if (promN < promM && promN < promT)
        {
            Console.WriteLine("El turno noche tiene el promedio de edades más bajo.");
        }

        Console.ReadKey();
        Console.Clear();
    }

    public static void P9()
    {
        Console.Clear();

        Console.WriteLine("Problema 9: \n\tEn un banco se procesan datos de las cuentas corrientes de sus clientes. De cada cuenta corriente se conoce: número de cuenta y saldo actual. El ingreso de datos debe finalizar al ingresar un valor negativo en el número de cuenta. Se pide confeccionar un programa que lea los datos de las cuentas corrientes e informe:\n\t\ta) De cada cuenta: número de cuenta y estado de la cuenta según su saldo, sabiendo que: \n\t\t\tEstado de la cuenta 'Acreedor'; si el saldo es > 0.\n\t\t\t\t\t\t'Deudor' si el saldo es < 0. \n\t\t\t\t\t\t'Nulo' si el saldo es = 0.\n\t\tb) La suma total de los saldos acreedores.\n");

        int numeroCuenta;
        double saldoAct, sumSal = 0;

        do
        {
            Console.Write("Ingrese el número de cuenta (ingrese un valor negativo para salir): ");
            numeroCuenta = Convert.ToInt32(Console.ReadLine());

            if (numeroCuenta < 0)
            {
                break;
            }
                
            Console.Write("Ingrese el saldo actual de la cuenta: ");
            saldoAct = Convert.ToDouble(Console.ReadLine());

            string cuenta;
            if (saldoAct > 0)
            {
                cuenta = "Acreedor";
                sumSal = sumSal + saldoAct;
            }
            else if (saldoAct < 0)
            {
                cuenta = "Deudor";
            }
            else
            {
                cuenta = "Nulo";
            }

            Console.WriteLine($"\nNúmero de cuenta: {numeroCuenta}");
            Console.WriteLine($"Estado de la cuenta: {cuenta}\n");
        } while (true);

        Console.WriteLine($"La suma total de los saldos acreedores es: {sumSal}");

        Console.ReadKey();
        Console.Clear();
    }

    public static void P10()
    {
        Console.Clear();

        Console.WriteLine("Problema 10: \n\tSe tienen las notas del primer parcial de los alumnos de dos cursos, el curso A y el curso B, cada curso cuenta con 5 alumnos. Realizar un programa que muestre el curso que obtuvo el mayor promedio general.\n");

        int[] A = new int[5];
        int[] B = new int[5];

        double sumA = 0, sumB = 0, promA = 0, promB = 0;

        Console.WriteLine("Curso A\n");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write($"Ingrese nota del alumno {i + 1}: ");
            A[i] = Convert.ToInt32(Console.ReadLine());

            sumA = sumA + A[i];
        }

        Console.WriteLine("\nCurso B\n");
        for (int i = 0; i < B.Length; i++)
        {
            Console.Write($"Ingrese nota del alumno {i + 1}: ");
            B[i] = Convert.ToInt32(Console.ReadLine());

            sumB = sumB + B[i];
        }

        promA = sumA / 5;
        promB = sumB / 5;

        Console.WriteLine($"\nEl curso A tuvo un promedio de {promA}\nEl curso B tuvo un promedio de {promB}");

        if (promA > promB) Console.WriteLine("\nEl curso con mejor promedio fue el A.");
        else if (promB > promA) Console.WriteLine("\nEl curso con mejor promedio fue el B.");

        Console.ReadKey();
        Console.Clear();
    }
}