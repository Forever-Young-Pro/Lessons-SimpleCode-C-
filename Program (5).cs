using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les34
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[,,] myArray = /*new int[4, 3, 5]*/
            //{


            //    { 
            //        { 1, 2 },
            //        { 1, 2 }
            //    },
            //    {
            //        { 1, 2 },
            //        { 1, 2 }
            //    },
            //    {
            //        { 1, 2 },
            //        { 1, 2 }
            //    }
            //};



            //myArray[0, 1, 1] = 55;

            //Console.WriteLine(myArray[0, 0, 1]);


            Random random = new Random();

            int[,,] myArray = new int[4, 3, 5];

            for (int i = 0; i < myArray.GetLength(0); i++)
            {
                Console.WriteLine("Page: " + (i + 1)) ;
                for (int j = 0; j < myArray.GetLength(1); j++)
                {
                    for (int k = 0; k < myArray.GetLength(2); k++)
                    {


                        myArray[i, j, k] = random.Next(100);
                        
                        Console.WriteLine(myArray[i, j, k] + "  " );








                    }


                    Console.WriteLine( "_______________");







                }



                 






            }








            Console.ReadLine();

        }
    }
}
