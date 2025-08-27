using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    internal class Acciones
    {
        public class acciones
        {
            public int sumar(int a, int b)
            {
                return a + b;
            }

            public int restar(int c, int d)
            {
                return c - d;
            }

            public int multiplicar(int a, int b)
            {
                return a * b;
            }

            public double dividir(int a, int b)
            {
                if (b == 0)
                {
                    Console.WriteLine("Error: División entre cero.");
                    return 0;
                }
                return (double)a / b;
            }
        }
    }
}
