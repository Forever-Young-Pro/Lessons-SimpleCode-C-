using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = int.Parse(Console.ReadLine());

            for ( ; i >= 0; i--)
            {
                Console.WriteLine(i);
            }

            //for (int i = 0,j = 5; i < 10 && j < 12; i++, j++)
            //{
            //    Console.WriteLine("i: " + i);
            //    Console.WriteLine("j: " + j);
            //}

            //Console.ReadLine();
        }
    }
}
