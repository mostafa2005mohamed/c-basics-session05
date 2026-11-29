using System;
using System.Collections.Generic;
using System.Text;

namespace ass4
{
    enum genre
    {
        fiction,
        nofiction,
        science,
        history

    }
    internal class book
    {
        private string password = "secret";
        internal int copiesinstock = 5;
        public string title;
        public genre bookgenre;

    }
}
