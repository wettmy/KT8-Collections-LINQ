using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book {id = 1 , title = "преступление и наказание", author = "Федор Достоевский"},
                new Book {id = 2, title = "transgumanism inc.", author = "Виктор Пелевин"},
                new Book {id =3, title = "дракула", author = "Брым Стокер"},
                new Book {id =4, title = "своя комната", author = "Вирджиния Вулф"},
                new Book {id =5, title = "размышления императора", author = "Марк Аврелий"}
            };

            Dictionary<int, string> entries = new Dictionary<int, string>()
            {
                {1, "дарина"},
                {3, "лера"},
                {5, "паша"}
            };

            HashSet<string> readers = new HashSet<string>()
            {
                "дарина",
                "лера",
                "паша",
                "саша"
            };

            Console.WriteLine("каталог книг:");
            foreach (Book book in books)
            {
                Console.WriteLine(book.id + ". " + book.title + " - " + book.author);
            }

            Console.WriteLine("\nвыданные книги:");
            foreach (var item in entries)
            {
                Console.WriteLine("id книги: " + item.Key + " | читатель: " + item.Value);
            }

            Console.WriteLine("\nуникальные читатели:");
            foreach (string reader in readers)
            {
                Console.WriteLine(reader);
            }
        }
    }

    class Book
    {
        public int id {  get; set; }
        public string title { get; set; }
        public string author { get; set; }
    }
}
