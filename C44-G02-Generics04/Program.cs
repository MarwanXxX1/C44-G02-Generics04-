using System;
using System.Collections.Generic;

namespace Assignment03
{
    #region Book Class
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {Title}, Authors: {string.Join(", ", Authors)}, " +
                   $"Published on: {PublicationDate.ToShortDateString()}, Price: {Price:C}";
        }
    }
    #endregion

    #region BookFunctions Class
    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            return string.Join(", ", B.Authors);
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString("C");
        }
    }
    #endregion

    #region Delegate Definitions
    public delegate string BookDelegate(Book b); // User-defined delegate
    #endregion

    #region LibraryEngine Class
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> bList, BookDelegate fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
    #endregion

    #region Program Execution
    class Program
    {
        static void Main(string[] args)
        {
            List<Book> myBooks = new List<Book>
            {
                new Book("978-0131103627", "The C Programming Language", new string[] { "Kernighan", "Ritchie" }, new DateTime(1988, 4, 1), 39.99m),
                new Book("978-0321125217", "Domain-Driven Design", new string[] { "Eric Evans" }, new DateTime(2003, 8, 30), 54.99m)
            };

            #region a. User Defined Delegate Datatype (GetTitle)
            BookDelegate titleDelegate = BookFunctions.GetTitle;
            Console.WriteLine("Using User Defined Delegate (Title):");
            LibraryEngine.ProcessBooks(myBooks, titleDelegate);
            #endregion

            #region b. BCL Delegate (GetPrice)
            Func<Book, string> priceFunc = BookFunctions.GetPrice;
            Console.WriteLine("\nUsing BCL Delegate (Price):");
            foreach (Book b in myBooks)
            {
                Console.WriteLine(priceFunc(b));
            }
            #endregion

            #region c. Anonymous Method (GetISBN)
            Func<Book, string> isbnFunc = delegate (Book b)
            {
                return b.ISBN;
            };
            Console.WriteLine("\nUsing Anonymous Method (ISBN):");
            foreach (Book b in myBooks)
            {
                Console.WriteLine(isbnFunc(b));
            }
            #endregion

            #region d. Lambda Expression (GetPublicationDate)
            Func<Book, DateTime> dateFunc = (b) => b.PublicationDate;
            Console.WriteLine("\nUsing Lambda Expression (Publication Date):");
            foreach (Book b in myBooks)
            {
                Console.WriteLine(dateFunc(b).ToShortDateString());
            }
            #endregion
        }
    }
    #endregion
}
