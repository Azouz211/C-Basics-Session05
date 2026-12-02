using C_Basics05.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Basics05
{
    internal class Book
    {
        private string Password = "secret";
        internal int copiesInStock = 5;
        public string Title = "Clean Code";
        public GenreEnum Genre = GenreEnum.Science;

    }
}
