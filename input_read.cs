using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace input_reading
{
    class Program
    {
        static void Main(string[] args)
        {
            string s;
            int n;

            Console.WriteLine("enter a string value :");
            s=Console.ReadLine();
            Console.WriteLine($"string is : {s}");

            Console.WriteLine("enter a integer value :");
            n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Integer is : {n}");

            Console.ReadKey();
        }
    }
}
