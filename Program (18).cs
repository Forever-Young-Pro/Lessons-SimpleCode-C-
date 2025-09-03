using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programm23
{
    internal class Program
    {
        static void Main(string[] args)
        {

            bool accessAllowed;

            string storedPssword = "qwerty";
            string enteredPassword = Console.ReadLine();

            if (enteredPassword == storedPssword)
            {
                accessAllowed = true;

            }
            else
            {
                accessAllowed = false;
            }
            Console.WriteLine(accessAllowed);
        }
    }
}
