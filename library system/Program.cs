using System.ComponentModel.Design;
using System.Transactions;

namespace library_system
{
    class Book
    {
        public String title;
        public String author;
        public int isbn;
        public bool isavailable;

        public Book(string title, string author, int isbn, bool isavailable)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
            this.isavailable = true;

        }
    }
    class Library
    {
        List<Book> books = new List<Book>(); //list from class book

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("book added");
        }
        public void Searchbook(string search)
        {
            bool found = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].title == search || books[i].author == search)
                {
                    Console.WriteLine("book found");
                    found = true;
                }
                
                //else Console.WriteLine("book  not found");

            }
            if (!found)
            {
                Console.WriteLine("book not found");
            }

        }
        public void Borrowed(int isbn)
        {
            bool found = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].isbn == isbn)
                {
                    found = true;

                    if (books[i].isavailable)
                    {
                        books[i].isavailable = false;
                        Console.WriteLine("book borrowed");
                    }
                    else
                    {

                        Console.WriteLine("book already borrowed");

                    }
                }
            }
            if(!found)
            Console.WriteLine("book not found");

        }
        public void Returnbook(int isbn)
        {
            bool found = false;
            for (int i = 0; i < books.Count; i++)
             {
                found = true;

                if (books[i].isbn == isbn)
                    {
                    found = true;
                    if (books[i].isavailable)
                    {
                        Console.WriteLine("book was not borrowed");
                    }
                    else
                    {
                        books[i].isavailable = true;
                        Console.WriteLine("book returned");
                    }
                  }
             }
            if (!found)

                Console.WriteLine("book not found");
            
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
            Library li=new Library();

            while (true)
            {
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Search Book");
                Console.WriteLine("3. Borrow Book");
                Console.WriteLine("4. Return Book");
                Console.Write("Choose an option: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice) {
                    case 1:
                        Console.Write("enter name od book");
                        String title=Console.ReadLine();
                        Console.Write("enter name of author");
                        String author = Console.ReadLine(); 
                        Console.Write("enter number of isbn");
                        int isbn = Convert.ToInt32(Console.ReadLine());


                        Book b= new Book(title, author,isbn,true);
                        li.AddBook(b);


                        break;

                    case 2:
                        Console.Write("Enter Title or Author to search");
                        string search = Console.ReadLine();

                        li.Searchbook(search);
                        break;
                    case 3:
                        Console.Write("Enter isbn to borrow the book");
                        int borrowisbn = Convert.ToInt32(Console.ReadLine());

                        li.Borrowed(borrowisbn);
                        break;
                    case 4:
                        Console.Write("Enter isbn to return the book");
                        int returnisbn = Convert.ToInt32(Console.ReadLine());

                        li.Returnbook(returnisbn);
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                    }
                 }



             }
        }
}
