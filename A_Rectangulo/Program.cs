using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Rectangulo
{
    class Program
    {
        static void Main(string[] args)
        {
            int b, h, r;
                Console.WriteLine("Ingresa la Base del rectángulo: ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ahora ingresa la Altura del rectángulo: ");
            h = int.Parse(Console.ReadLine());

            r = b * h;
                Console.Write("El Área de tu rectángulo es: " + r);
        }
    }
}
