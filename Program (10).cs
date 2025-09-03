using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les31
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] myArray = new int[,] {
               {2,5,43,6,24},
               { 3,5,6,2,5 },
               { 3,5,6,2,6 },
               { 3,5,6,2,4 }
             };

            //Console.WriteLine(myArray.Rank);

            //Console.WriteLine(myArray.Length);

            //Console.WriteLine(myArray.GetLength(0));

            int height = myArray.GetLength(0);

            int width = myArray.GetLength(1); 
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Console.Write(myArray[y, x] + "\t");
                     

                }
                Console.WriteLine();
            }
        }
    }
}
