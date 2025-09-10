using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Book
    {
        public string BookName { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

    }


    public class BorrowedBook
    {
        public string Username { get; set; }
        public Book Book { get; set; }

    }

}

