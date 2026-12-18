using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void _1()
        {
            int[] x = {-2,- 1, 0, 1, 2};
            int m = Convert.ToInt16(Console.ReadLine());
            int[] y = new int[5];
            for (int i = 0; i < 5; i++)
            {
                if (x[i] > Math.Abs(m))
                {
                    y[i] = x[i];
                }
            }
            Console.WriteLine(m);

            foreach (int e in x)
            {
                Console.Write($"{e} ");
            }

            Console.WriteLine();

            foreach (int e in y)
            {
                Console.Write($"{e} ");
            }
        }
        static void Main(string[] args)
        {
            _1();
        }
    }
}
