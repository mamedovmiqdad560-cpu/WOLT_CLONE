using System;
using System.Collections.Generic;
using System.Text;

namespace WOLT.MODELS
{
    public class Food
    {
        public string Name { get; set; }
        public decimal Price {  get; set; }


        public Food(string name, decimal price)
        {
            this.Name = name;
            this.Price = price;

        }


    }

}
