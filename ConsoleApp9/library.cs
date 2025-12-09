using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{

    public class Library : IDisposable
    {
        private List<Book> books = new List<Book>();
        private bool disposed = false;

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void ShowBooks()
        {
            Console.WriteLine("Books in the library:");
            foreach (var b in books)
            {
                b.ShowInfo();
            }
        }

        public void Dispose()
        {
            if (!disposed)
            {
                Console.WriteLine("Dispose called for Library. Clearing the book list...");
                books.Clear();
                disposed = true;
            }
        }
    }
}
