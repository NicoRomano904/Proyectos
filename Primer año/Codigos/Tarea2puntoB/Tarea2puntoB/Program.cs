using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Tarea2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la fecha actual: ");
            string fecha = Console.ReadLine();

            Console.WriteLine("Ingrese primer numero: ");
            double n1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese segundo numero: ");
            double n2 = Convert.ToDouble(Console.ReadLine());

            Console.Clear();

            double n3 = n1 + n2;
            double potencia = Math.Pow(n3, 2);

            Console.WriteLine("La fecha actual es: " + fecha);
            Console.WriteLine("La suma de los 2 numeros es: " + n3);
            Console.WriteLine("La potencia de ese numero es: " + potencia);
            Console.ReadLine();
        }
    }
}