using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] myArray = { 111, 10, 4, 99, 49, 64, 77, 4, 42, 5 };

            int result = myArray.Max();




            Console.WriteLine(result);

            Console.WriteLine(myArray.Where(i => i % 2 != 0).Min());


            int[] result = myArray.Distinct().ToArray();






        }
    }
}
