using DomaiunLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace ServiceLayer.Services
{
    internal class BookService
    {
        private readonly AppDbContext _context;

        public BookService()
        {
            _context = new AppDbContext();
        }



    }
}
