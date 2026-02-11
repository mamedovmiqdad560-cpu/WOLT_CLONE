using System;
using System.Collections.Generic;
using System.Text;

namespace WOLT.MODELS
{
    public class Order
    {
        public User User;
        public Restaurant Restaurant;
        public Food[] Foods;
        public string Type;  
        public string Status; 
        public decimal TotalPrice;

        public Order(User user, Restaurant restaurant, Food[] foods, string type)
        {
            User = user;
            Restaurant = restaurant;
            Foods = foods;
            Type = type;
            Status = "Accepted";

            decimal total = 0;
            for (int i = 0; i < foods.Length; i++)
                if (foods[i] != null)
                    total += foods[i].Price;

            TotalPrice = total;
        }
    }
}


