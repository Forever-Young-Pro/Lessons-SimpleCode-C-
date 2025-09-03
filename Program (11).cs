using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] myArray1 = new int[3, 5]
            {
                {2,5,43536,6,24},
                {3,5,6,2,5 },
                {3,5,6,2,6 }
            };

            int[,] myArray2 = new int[,]
            {
                {2,5,43536,6,24},
                {3,5,5,5,6},
                {3,5,6,2,6 }
            };

            int[,] myArray3 =  
            {
                {2,5,43536,6,24},
                {3,5,6,2,5 },
                {3,5,6,2,6 }
            };

            foreach (var item in myArray1)
            {
                Console.Write(item + "");
            }






            Console.WriteLine(myArray1[0,0]);
        }
    }
}
