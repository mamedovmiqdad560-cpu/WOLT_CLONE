using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WOLT.MODELS
{
    public class RestaurantAdmin
    {
        public string Nickname {
            get
            {
                return field;
            }
            set
            {
                if (Regex.IsMatch(value, @"^[A-Za-z]{6,}$"))
                {
                    field = value;
                }

                else
                {
                    Console.WriteLine("Daxil edilen sifre standartlara uygun deyil!");
                    field = null;


                }



            }
        }
        public string Password {
            get
            {
                return field;

            }
            set
            {
                if (Regex.IsMatch(value, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*[^A-Za-z0-9]).{4,}$"))
                {
                    field = value;
                }
                else
                {
                    Console.WriteLine("Daxil edilen sifre standartlara uygun deyil!");
                    field = null;
                }
            }
        }
        public Restaurant Restaurant { get; set; }

        public RestaurantAdmin(string name,string password,Restaurant restaurant) { 
            this.Nickname=name;
            this.Password=password;
            this.Restaurant=restaurant;
        
        }
    }


}
