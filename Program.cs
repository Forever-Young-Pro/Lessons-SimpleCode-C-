using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les39
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string str = null;

            //Console.WriteLine(str ?? "нет данных"); 

            //string str = null;
            //string result = str ?? "default string";

            //Console.WriteLine("количество символов строке " + result.Length);

            string str = null;
            string result = str ??= "default string";

            Console.WriteLine("количество символов строке " + result.Length);






        }
    }
}
