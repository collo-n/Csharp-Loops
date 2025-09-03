using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //While Loop
            int i = 0;
            while (i < 5)
            {
                Console.WriteLine(i);
                i++;
            }

            //Do While Loop
            int v = 0;
            do
            {
                Console.WriteLine(v);
                v++;
            }
            while (v < 5);

            //For Loop
            for (int j = 0; j < 6; j = j + 2)
            {
                Console.WriteLine(j);
            }

            //Nested Loops

            //Outer Loop
            for (int x = 1; x <= 2; ++x)
            {
                Console.WriteLine("Outer Loop: " + x);
                //Inner Loop
                for (int j = 1; j <= 3; ++j)
                {
                    Console.WriteLine("  Inner Loop: " + j);
                }
            }

            //Foreach Loop
            string[] cars = { "BMW", "Volvo", "Ford", "Mazda" };
            foreach (string car in cars)
            {
                Console.WriteLine(car);
            }

            //Break Statement
            for (int n = 0; n < 20; n++)
            {
                if (n == 19)
                {
                    break;
                }
                Console.WriteLine(n);
            }

            //Continue Statement
            for (int m = 0; m < 10; m++)
            {
                if (m == 4)
                {
                    continue;
                }
                Console.WriteLine(m);
            }

            //Break and Continue in While Loop

            //Break Example
            int a = 0;
            while (a < 10)
            {
                Console.WriteLine(a);
                a++;
                if (a == 4)
                {
                    break;
                }
            }

            //Continue Example
            int b = 0;
            while (b < 10)
            {
                if (b == 4)
                {
                    b++;
                    continue;
                }
                Console.WriteLine(b);
                b++;
            }
        }
    }
}
