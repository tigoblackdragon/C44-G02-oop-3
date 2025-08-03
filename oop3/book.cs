using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop3
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, ISBN: {ISBN}");
        }
    }

    public class EBook : Book
    {
        public double FileSizeMB { get; set; }

        public EBook(string title, string author, string isbn, double fileSize)
            : base(title, author, isbn)
        {
            FileSizeMB = fileSize;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"File Size: {FileSizeMB} MB");
        }
    }

    public class PrintedBook : Book
    {
        public int PageCount { get; set; }

        public PrintedBook(string title, string author, string isbn, int pageCount)
            : base(title, author, isbn)
        {
            PageCount = pageCount;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Page Count: {PageCount}");
        }
    }
    /*Demonstrate how inheritance simplifies the design.
     * Code duplication (Title, Author, ISBN appear in both).

    Any change (e.g., adding Publisher) must be made in both classes.

    Displaying books requires writing separate methods for each type.

    Managing lists of books becomes hard — you'd need separate collections:*/
}
