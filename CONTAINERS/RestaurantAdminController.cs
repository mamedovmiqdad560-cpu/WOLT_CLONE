using System;
using System.Collections.Generic;
using System.Text;
using WOLT.MODELS;

namespace WOLT.CONTAINERS
{
    public class RestaurantAdminController
    {
        public RestaurantAdmin[] admins;

        public RestaurantAdminController()
        {
            this.admins = new RestaurantAdmin[1];
        }
        public RestaurantAdmin[] Getadmins()
        {
            return this.admins;
        }
        public void AddAdmin(RestaurantAdmin admin)
        {
            if (CheckProfileUniqueness(admin.Nickname, admin.Password))
            {
                this.admins[this.admins.Length - 1] = admin;

                Array.Resize(ref this.admins, this.admins.Length + 1);
            }
        }

        public void AddAdmin(string nickname, string password,Restaurant restaurant)
        {
            if (CheckProfileUniqueness(nickname, password))
            {
                this.admins[this.admins.Length - 1] =
                            new RestaurantAdmin(nickname, password,restaurant);

                Array.Resize(ref this.admins, this.admins.Length + 1);
            }
        }

        public RestaurantAdmin GetAdmin(string nickname, string password)
        {
            foreach (RestaurantAdmin admin in this.admins)
            {
                if (admin == null) {
                    continue;
                } 

                if (nickname.ToLower() == admin.Nickname.ToLower()
                    && password == admin.Password)
                {
                    return admin;
                }
            }

            Console.WriteLine("Daxil olunan melumatlar uzre admin tapilmadi!");
            return null;
        }

        private bool CheckProfileUniqueness(string nickname, string password)
        {
            foreach (RestaurantAdmin admin in this.admins)
            {
                if (admin == null)
                    continue;

                if (admin.Nickname.ToLower() == nickname.ToLower())
                {
                    Console.WriteLine("Bu nickname artiq istifade olunur!");
                    return false;
                }

                if (admin.Password == password)
                {
                    Console.WriteLine("Bu sifre ile artiq bir admin movcuddur!");
                    return false;
                }
            }

            return true;
        }

    }
}
    


