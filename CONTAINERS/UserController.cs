using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using WOLT.MODELS;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CONTACTS.Controllers
{
    public class UserController
    {
        public User[] users;

        public UserController()
        {
            this.users = new User[1];
        }

        public User[] Getprofiles()
        {
            return this.users;
        }

        public void ShowAllprofiles()
        {
            if (this.users.Length == 1 && this.users[0] == null)
            {
                Console.WriteLine("There is no profile!");
            }
            else
            {
                foreach (User user in this.users)
                {
                    if (user == null)
                    {
                        continue;
                    }

                    Console.WriteLine(
                        $"Profile -> {Array.IndexOf(this.users, user) + 1}\n" +
                        $"Name: {user.Nickname}\n" +
                        $"Password: {user.Password}\n" +
                        $"====================");
                }
            }
        }

        public void AddUser(User user)
        {
            if ( CheckProfileUniqueness(user.Nickname, user.Password))
            {
                this.users[this.users.Length - 1] = user;

                Array.Resize(ref this.users, this.users.Length + 1);
            }
        }

        public void Addprofile(string nickname, string password,decimal balance, bool IsAdmin)
        {
            if (CheckProfileUniqueness(nickname, password))
            {
                this.users[this.users.Length - 1] =
                            new User(nickname, password,balance, IsAdmin);

                Array.Resize(ref this.users, this.users.Length + 1);
            }
        }

        public User GetProfile(string nickname, string password)
        {
            foreach (User profile in this.users)
            {
                if (profile == null)
                    continue;

                if (nickname.ToLower() == profile.Nickname.ToLower()
                    && password == profile.Password)
                {
                    return profile;
                }
            }

            return null;
            Console.WriteLine("Bele istifadeci tapilmadi");
        }

        public Order[] GetUserOrders(User user, Restaurant restaurant)
        {
            Order[] userOrders = new Order[restaurant.Orders.Length];
            int index = 0;

            for (int i = 0; i < restaurant.Orders.Length; i++)
            {
                if (restaurant.Orders[i] != null &&
                    restaurant.Orders[i].User == user)
                {
                    userOrders[index] = restaurant.Orders[i];
                    index++;
                }
            }

            return userOrders;
        }

        private bool CheckProfileUniqueness(string nickname, string password)
        {
            foreach (User user in this.users)
            {
                if (user == null)
                    continue;

                if (user.Nickname.ToLower() == nickname.ToLower())
                {
                    Console.WriteLine("Bu nickname artiq istifade olunur!");
                    return false;
                }

                if (user.Password == password)
                {
                    Console.WriteLine("Bu sifre ile artiq bir profil movcuddur!");
                    return false;
                }
            }

            return true;
        }

    }
}

