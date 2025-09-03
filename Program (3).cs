using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Messi('f');
            Messi(1, 3, 5);
            Messi(3, 5);
        }

        static void Messi(char a)
        { 
            Console.WriteLine("это char " + a);
        }

        static void Messi(int a,int b)
        {
            Console.WriteLine("это а и б" + a + " и " + b );
        }

        static void Messi(int a, int b,int c,int nb)
        {
            Console.WriteLine("это a b c    " + a + " " + b + " " + c);
        }
        /// <summary>
        /// Возвращает сумму чисел a b c
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="c"></param>
        /// <returns></returns>
        static int Messi(int a, int b, int c)
        {
            int result = a + b + c;
            return result;
        }


    }
}
