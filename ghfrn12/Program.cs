using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ghfrn12
{
    internal class Program
    {

        static void Main(string[] args)
        {
            double resultA = Cuculator.Add(11, 5);

            double resultS = Cuculator.Subtract(100, 5);

            double resultM = Cuculator.Multiply(8, 5);


            double resultD = Cuculator.Divide(30, 5);

           

            Console.WriteLine($"11 + 5 = {resultA}");


            Console.WriteLine($"100 - 5 = {resultS}");

            Console.WriteLine($"8 * 5 = {resultM}");

            Console.WriteLine($"30/ 5 = {resultD}");

            
            double resultDD = Cuculator.Divide(80, 0);  // Сообщение выведется здесь
             Console.Write("80 / 0 = ");  Console.WriteLine(resultDD);


        }
    }
}