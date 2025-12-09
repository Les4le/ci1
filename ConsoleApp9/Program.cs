namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // book # 1

            //Console.WriteLine("=== Testing Book ===");

            //using (var book = new Book("The Master and Margarita", "Bulgakov", 1967, 450))
            //{
            //    book.ShowInfo();
            //}

            //var b = new Book("Shadows of Forgotten Ancestors", "Kotsiubynsky", 1911, 300);
            //b = null;

            //GC.Collect();
            //GC.WaitForPendingFinalizers();

            //Console.WriteLine("=====================");

            // library # 2

            Console.WriteLine("=== Testing Library ===");

            using (var lib = new Library())
            {
                lib.AddBook(new Book("1984", "George Orwell", 1949, 328));
                lib.AddBook(new Book("The Adventures of Tom Sawyer", "Mark Twain", 1876, 274));

                lib.ShowBooks();
            }

            Console.WriteLine("========================");

        }
    }
}
