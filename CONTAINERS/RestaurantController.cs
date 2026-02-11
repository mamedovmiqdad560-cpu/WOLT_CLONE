using System;
using System.Collections.Generic;
using System.Text;
using WOLT.MODELS;



namespace WOLT.CONTAINERS
{
    public class RestaurantController
    {
        public Restaurant Restaurant;

        public RestaurantController(Restaurant restaurant)
        {
            this.Restaurant = restaurant;
        }

        public Menu ShowMenu()
        {
            return Restaurant.Menu;
        }

        public Order CreateOrder(User user, Food[] selectedFoods, string type)
        {
            Order order = new Order(user, Restaurant, selectedFoods, type);

            if (user.Balance < order.TotalPrice)
                return null;

            user.Balance -= order.TotalPrice;

            Restaurant.Orders[Restaurant.OrderCount] = order;
            Restaurant.OrderCount++;

            return order;
        }

        public Order[] GetOrders()
        {
            return Restaurant.Orders;
        }

        public void ChangeOrderStatus(Order order, string newStatus)
        {
            
            if (order.Type.ToLower().Equals("takeaway") )
            {
                if (order.Status == "Accepted" && newStatus == "Preparing")
                {
                    order.Status = newStatus;
                    
                }

                if (order.Status == "Preparing" && newStatus == "Ready")
                {
                    order.Status = newStatus;
                    
                }

                if (order.Status == "Ready" && newStatus == "Delivered")
                {
                    order.Status = newStatus;
                    
                }
            }

            
            if (order.Type.ToLower().Equals("delivery"))
            {
                if (order.Status == "Accepted" && newStatus == "Preparing")
                {
                    order.Status = newStatus;
                    
                }

                if (order.Status == "Preparing" && newStatus == "On the way")
                {
                    order.Status = newStatus;
                    
                }

                if (order.Status == "On the way" && newStatus == "Delivered")
                {
                    order.Status = newStatus;
                    
                }
            }

            
        }

    }
}

