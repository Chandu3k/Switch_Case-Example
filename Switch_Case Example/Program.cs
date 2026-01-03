using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch_Case_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Job Location");
            String name = Console.ReadLine();

            switch (name)
            {
                case "Hyderabad":
                    Console.WriteLine("I am currentely Working in Hyderabad");
                    break;
                case "Bangelore":
                    Console.WriteLine("I am currentely Working in Bangelore");
                    break;
                case "Chennai":
                    Console.WriteLine("I am currentely Working in Chennai");
                    break;
                case "Mumbai":
                    Console.WriteLine("I am currentely Working in Maumbai");
                    break;
                default:
                    Console.WriteLine("Please Enter Valid City Name");
                    break;


            }


        }
    }
}
