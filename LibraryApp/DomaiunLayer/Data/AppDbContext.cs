using DomaiunLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomaiunLayer.Data
{
    public class AppDbContext
    {
        public Book[] GetAllBooks()
        {
            Book book1 = new Book()
            {
                Id = 1,
                Name = " The Little Prince "
            };

            Book book2 = new Book()
            {
                Id = 2,
                Name = " Harry Potter "
            };

            Book book3 = new Book()
            {
                Id = 3,
                Name = " The Hobbit "
            };

            Book[] books = new Book[] { book1, book2, book3 };

            return books;
        }

    }
}
