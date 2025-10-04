using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple
{
    public  class Product
    {


        public string Name { get; set; }
        public Size Size { get; set; }
        public Color Color { get; set; }

        public Product(string name, Color color, Size size)
        {
            Name = name;
            Color = color;
            Size = size;
            
        }
    }
}
