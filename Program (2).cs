using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace les37
{
    internal class Program
    {



        static int j = 0;

        static void Foo()
        {
            j = 1;
            Console.WriteLine(j);
        }

             


        static void Main(string[] args)


        {
             
            for (int i = 0; i < 10; i++)
            {
                i++;
            }

            Foo();


             
        }
    }
}
