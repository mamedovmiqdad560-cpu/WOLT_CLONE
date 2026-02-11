using System;
using System.Collections.Generic;
using System.Text;
using WOLT.MODELS;

namespace WOLT.MODELS
{
    public class Restaurant
    {
        public string RestaurantName {  get; set; }
        public Menu Menu { get; set; }
        public Order[] Orders { get; set; }
        public int OrderCount {  get; set; }

        public Restaurant(string restaurantName) { 
            this.RestaurantName = restaurantName;
            Menu = new Menu();
            Orders = new Order[20];
            OrderCount = 0;
        
        }
    }

}
