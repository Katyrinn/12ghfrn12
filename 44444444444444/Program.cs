using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _44444444444444
{



    public class ObjectCounter
    {
        private static int count = 0;

        public ObjectCounter()
        {
            count++;
        }

        public static void PrintCount()
        {
            Console.WriteLine($"Количество объектов: {count}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ObjectCounter.PrintCount(); 

            ObjectCounter pos = new ObjectCounter();
            ObjectCounter woi = new ObjectCounter();
            ObjectCounter woia = new ObjectCounter();
            ObjectCounter woiq = new ObjectCounter();

            ObjectCounter.PrintCount();

            ObjectCounter sdi = new ObjectCounter();
            ObjectCounter.PrintCount(); 
        }
    }
}

