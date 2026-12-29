using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swap_nos
{
    class Program
    {
        static void Main(string[] args)
        {
            int a, b, t;

            Console.WriteLine("enter 1st number :");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter 2nd number :");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"before swap a={a} , b={b}");

            t = a;
            a = b;
            b = t;

            Console.WriteLine($"after swap a={a} , b={b}");

            Console.ReadKey();

        }
    }
}
