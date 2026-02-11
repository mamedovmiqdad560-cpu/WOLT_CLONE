using System;
using WOLT.MODELS;
using WOLT.CONTAINERS;
using CONTACTS.Controllers;

class Program
{
    static void Main(string[] args)
    {
        UserController userController = new UserController();
        RestaurantAdminController restaurantAdminController = new RestaurantAdminController();
        AdminController adminController = new AdminController(userController);

        User currentUser = null;
        RestaurantAdmin currentRestaurantAdmin = null;

        while (true)
        {
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Sign In");
            Console.WriteLine("0. Exit");
            Console.Write("Select: ");
            string choice = Console.ReadLine();

            if (choice == "0")
                break;

            if (choice == "1")
            {
                Console.Write("Nickname: ");
                string nickname = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                Console.Write("Balance: ");
                decimal balance = decimal.Parse(Console.ReadLine());

                Console.Write("Is Admin (true/false): ");
                bool isAdmin = bool.Parse(Console.ReadLine());

                userController.Addprofile(nickname, password, balance, isAdmin);
            }

            else if (choice == "2")
            {
                Console.Write("Nickname: ");
                string nickname = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                currentUser = userController.GetProfile(nickname, password);

                if (currentUser != null)
                {
                    if (currentUser.IsAdmin)
                        AdminPanel(adminController, restaurantAdminController);
                    else
                        UserPanel(currentUser, adminController, userController);
                }
                else
                {
                    currentRestaurantAdmin =
                        restaurantAdminController.GetAdmin(nickname, password);

                    if (currentRestaurantAdmin != null)
                        RestaurantAdminPanel(currentRestaurantAdmin);
                    else
                        Console.WriteLine("Login failed!");
                }
            }
        }
    }

    static void AdminPanel(AdminController adminController,
                           RestaurantAdminController restaurantAdminController)
    {
        while (true)
        {
            Console.WriteLine("\n--- ADMIN PANEL ---");
            Console.WriteLine("1. Create Restaurant");
            Console.WriteLine("2. Add Restaurant Admin");
            Console.WriteLine("3. Add Food to Restaurant");
            Console.WriteLine("0. Logout");
            Console.Write("Select: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            if (choice == "1")
            {
                Console.Write("Restaurant name: ");
                string name = Console.ReadLine();
                adminController.CreateRestaurant(name);
            }

            else if (choice == "2")
            {
                Console.Write("Nickname: ");
                string nick = Console.ReadLine();
                Console.Write("Password: ");
                string pass = Console.ReadLine();

                Console.WriteLine("Select restaurant number:");
                for (int i = 0; i < adminController.RestaurantCount; i++)
                    Console.WriteLine($"{i + 1}. {adminController.Restaurants[i].RestaurantName}");

                int index = int.Parse(Console.ReadLine());
                restaurantAdminController.AddAdmin(nick, pass,
                    adminController.Restaurants[index-1]);
            }

            else if (choice == "3")
            {
                Console.WriteLine("Select restaurant:");
                for (int i = 0; i < adminController.RestaurantCount; i++)
                    Console.WriteLine($"{i + 1}. {adminController.Restaurants[i].RestaurantName}");

                int rIndex = int.Parse(Console.ReadLine());
                Restaurant r = adminController.Restaurants[rIndex-1];

                Console.Write("Food name: ");
                string fname = Console.ReadLine();
                Console.Write("Price: ");
                decimal price = decimal.Parse(Console.ReadLine());

                adminController.AddMenu(r, new Food(fname, price));
            }
        }
    }

    static void UserPanel(User user,
                          AdminController adminController,
                          UserController userController)
    {
        while (true)
        {
            Console.WriteLine("\n--- USER PANEL ---");
            Console.WriteLine("1. View Restaurants");
            Console.WriteLine("2. My Orders");
            Console.WriteLine("0. Logout");
            Console.Write("Select: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            if (choice == "1")
            {
                for (int i = 0; i < adminController.RestaurantCount; i++)
                    Console.WriteLine($"{i+1}. {adminController.Restaurants[i].RestaurantName}");

                int rIndex = int.Parse(Console.ReadLine());
                Restaurant r = adminController.Restaurants[rIndex-1];
                RestaurantController rc = new RestaurantController(r);

                for (int i = 0; i < r.Menu.Foods.Length; i++)
                {
                    if (r.Menu.Foods[i] != null)
                        Console.WriteLine($"{i+1}. {r.Menu.Foods[i].Name} - {r.Menu.Foods[i].Price} manat");
                }

                Food[] selected = new Food[5];
                Console.Write("Select food number: ");
                selected[0] = r.Menu.Foods[int.Parse(Console.ReadLine())-1];

                Console.Write("Type (takeaway/delivery): ");
                string type = Console.ReadLine();

                rc.CreateOrder(user, selected, type);
            }

            else if (choice == "2")
            {
                Order[] orders = userController.GetUserOrders(user,
                    adminController.Restaurants[0]);

                foreach (Order o in orders)
                {
                    if (o != null)
                        Console.WriteLine($"{o.Restaurant.RestaurantName} | {o.Type} | {o.Status}");
                }
            }
        }
    }

    static void RestaurantAdminPanel(RestaurantAdmin admin)
    {
        RestaurantController rc = new RestaurantController(admin.Restaurant);

        while (true)
        {
            Console.WriteLine("\n--- RESTAURANT ADMIN ---");
            Console.WriteLine("1. View Orders");
            Console.WriteLine("2. Change Order Status");
            Console.WriteLine("0. Logout");
            Console.Write("Select: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            if (choice == "1")
            {
                foreach (Order o in rc.GetOrders())
                {
                    if (o != null)
                        Console.WriteLine($"{o.User.Nickname} | {o.Type} | {o.Status}");
                }
            }

            if (choice == "2")
            {
                Order[] orders = rc.GetOrders();
                

                Console.Write("Order number: ");
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index < 0 || index >= orders.Length)
                {
                    Console.WriteLine("Invalid order number!");
                    return;
                }

                if (orders[index] == null)
                {
                    Console.WriteLine("Order not found!");
                    return;
                }

                Console.Write("New status: ");
                string status = Console.ReadLine();

                rc.ChangeOrderStatus(orders[index], status);
                Console.WriteLine("Order status updated.");
            }

        }
    }
}
