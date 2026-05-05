using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG_ICE_04
{
    internal class Program
    {
        // Delegate definition
        delegate int DoubleNumber(int x);

        static void Main(string[] args)
        {
            //Anonymous Method
            DoubleNumber doubleAnon = delegate (int x)
            {
                return x * 2;
            };

            Console.WriteLine("Using Anonymous Method:");
            Console.WriteLine(doubleAnon(5)); // Output: 10

            Console.WriteLine();

            //Lambda Expression
            DoubleNumber doubleLambda = (int x) => x * 2;

            Console.WriteLine("Using Lambda Expression:");
            Console.WriteLine(doubleLambda(5)); // Output: 10

            Console.ReadLine();
        }
    }
}
