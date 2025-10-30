using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _44444444444
{



    public class Book
    {
        public readonly string ISBN;
        public string Title { get; set; }
        public string Avtor { get; set; }

        public Book(string isbn, string title, string avtor)
        {
            ISBN = isbn;
            Title = title;
            Avtor = avtor;
        }

        public void BookInfo()
        {
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Название: {Title}");
            Console.WriteLine($"Автор: {Avtor}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("0006987456321", "Мертвые души ", "Н.Гоголь");
            book1.BookInfo();

            

         
        }
    }
}
