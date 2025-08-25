using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();

            while (true)
            {
                switch (Menu())
                { 
                    case 1:
                    Console.WriteLine("Ingrese dos numeros a sumar");
                    int a = int.Parse(Console.ReadLine());
                    int b = int.Parse(Console.ReadLine());
                    Console.WriteLine("El resultado es " + acciones.sumar(a, b));
                    break;
                default:
                    break;

                }
            }
        }
        
           
        
        static int Menu()
        {
            int opc;
            Console.WriteLine("1)Sumar");
            Console.WriteLine("2)Restar");
            Console.WriteLine("3)Multiplicar");
            Console.WriteLine("4)Dividir");
            Console.WriteLine("5)Salir");
            opc = int.Parse(Console.ReadLine());
            return opc;
        }
    }
}
