using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les35
{
    internal class Program


    {
        static void PrintResult(int result)
        {
            Console.WriteLine("Результат сложения" + result);
        }

        static void PrintLine()
        {
            Console.WriteLine("Метод принт лайн был вызван");
        }



        static int Sum(int a, int b)
        {
             

            return a + b;
        }

        static void Main(string[] args)
        {
            int a, b, c;
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());

            c = Sum(a, b);


            Console.WriteLine(c);


            PrintLine();

            PrintResult(c);
        }
    }
}
