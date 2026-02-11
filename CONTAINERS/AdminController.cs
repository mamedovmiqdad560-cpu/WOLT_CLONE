using CONTACTS.Controllers;
using System;
using System.Collections.Generic;
using System.Text;

using WOLT.MODELS;

namespace WOLT.CONTAINERS
{
    public class AdminController
    {
        public UserController UserController;
        public Restaurant[] Restaurants;
        public int RestaurantCount;

        public AdminController(UserController userController)
        {
            UserController = userController;
            Restaurants = new Restaurant[20];
            RestaurantCount = 0;
        }

        public void CreateRestaurant(string name)
        {
            Restaurants[RestaurantCount] = new Restaurant(name);
            RestaurantCount++;
        }

        public void AddMenu(Restaurant restaurant, Food food)
        {
            for (int i = 0; i < restaurant.Menu.Foods.Length; i++)
            {
                if (restaurant.Menu.Foods[i] == null)
                {
                    restaurant.Menu.Foods[i] = food;
                    break;
                }
            }
        }
    }
}

