using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 100; i ++)
            {
                string msg = Console.ReadLine();

                Console.WriteLine(i);

                if (msg == "exit")
                { break; }
            }
        }
    }
}
