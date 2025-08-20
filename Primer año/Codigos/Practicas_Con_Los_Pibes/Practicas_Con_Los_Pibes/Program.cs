using System;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

namespace ayudaloco;

public static class Programa
{
    public static void Main()
    {
        /*Console.WriteLine("Ingrese valor I: ");
        int I = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese valor J: ");
        int J = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese valor K: ");
        int K = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese valor L: ");
        int L = Convert.ToInt32(Console.ReadLine());

        int div1 = I / J;
        int div2 = K / L;

        Console.WriteLine("La division de I/J es: "+div1+"\nLa division de K/L es: "+div2);

        if (I/J == K/L)
        {
            Console.WriteLine("Las divisiones son iguales");
        }
        else 
        {
            Console.WriteLine("Las divisiones son desiguales");
        }

        Console.ReadKey();  */

        Random ran = new Random();   
        int n1 = ran.Next(1, 100);
        int n2 = ran.Next(1, 100);
        int n3 = ran.Next(1, 100);

        Console.WriteLine($"El numero 1 es {n1}, el segundo numero {n2} y el tercer numero es {n3}");

        double prom = (n1 + n2 + n3) / 3;
        Console.WriteLine($"El promedio de esos numeros es: {prom}");

        Console.ReadKey();
    }
}