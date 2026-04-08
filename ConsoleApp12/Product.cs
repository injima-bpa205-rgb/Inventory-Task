using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    class Product
    {

        public string Name { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"Product: {Name}, Price: {Price}";
        }
    } 

}

