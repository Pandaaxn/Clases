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
                        Console.WriteLine("Ingrese dos numeros a sumar:");
                        int a = int.Parse(Console.ReadLine());
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es " + acciones.sumar(a, b)); 
                        break;

                    case 2:
                        Console.WriteLine("Ingrese dos numeros a restar:");
                        a = int.Parse(Console.ReadLine());
                        b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es " + acciones.restar (a, b)); 
                        break;

                    case 3:
                        Console.WriteLine("Ingrese dos numeros a multiplicar:");
                        a = int.Parse(Console.ReadLine());
                        b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es " + acciones.multiplicar(a, b)); 
                        break;

                    case 4:
                        Console.WriteLine("Ingrese dos numeros a dividir:");
                        a = int.Parse(Console.ReadLine());
                        b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es " + acciones.dividir(a, b)); 
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        return;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static int Menu()
        {
            Console.WriteLine("1) Sumar");
            Console.WriteLine("2) Restar");
            Console.WriteLine("3) Multiplicar");
            Console.WriteLine("4) Dividir");
            Console.WriteLine("5) Salir");
            return int.Parse(Console.ReadLine());
        }
    }
}
