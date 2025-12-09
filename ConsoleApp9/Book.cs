using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{

    public class Book : IDisposable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }

        private bool disposed = false;

        public Book(string title, string author, int year, int pages)
        {
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Book: {Title}, Author: {Author}, Year: {Year}, Pages: {Pages}");
        }

        ~Book()
        {
            Console.WriteLine("Finalizer of Book has been called.");
        }

        public void Dispose()
        {
            if (!disposed)
            {
                Console.WriteLine("Dispose method of Book has been called.");
                disposed = true;
                GC.SuppressFinalize(this);
            }
        }
    }

}
