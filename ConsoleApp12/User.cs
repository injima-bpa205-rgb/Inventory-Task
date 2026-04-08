using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    class User
    {
        public string Username { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {

            return $"User: {Username}, Age: {Age}";
        }
    }
}
