using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_work_12_Starov
{
    internal class Book
    {
        private readonly int ISBN;
        private string book_name;
        private string author;
        public Book(int ISBN, string bookName, string Author)
        {
            this.ISBN = ISBN;
            this.book_name = bookName;
            this.author = Author;
        }
        public string BookName { get { return book_name; } set { book_name = value; } }
        public string AutorName { get { return author; } set { author = value; } }

        public void Info()
        {
            Console.WriteLine($"Номер книги: {ISBN}, название: {book_name}, автор: {author}");
        }
    }
}