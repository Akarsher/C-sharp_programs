using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace example1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1 = 10, n2 = 20, s;
            s = n1 + n2;

            Console.WriteLine(s);

            Console.WriteLine("sum is " + s);

            Console.WriteLine($"sum of {n1} and {n2} is {s}");

            Console.WriteLine("sum of 2 numbers is : {0}", s);

            Console.WriteLine("sum of {0} and {1} is {2}",n1,n2,s);

            Console.ReadKey();
        }
    }
}
