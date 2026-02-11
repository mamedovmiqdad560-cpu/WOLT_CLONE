using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WOLT.MODELS
{
    public class User
    {
        public string Nickname
        {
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
        public string Password
        {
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
        public decimal Balance { get; set; }
        public bool IsAdmin = false;

        public User(string nickname, string password,decimal balance, bool IsAdmin = false)
        {
            this.Nickname = nickname;
            this.Password = password;
            this.Balance = balance;
            this.IsAdmin = IsAdmin;


        }

    }

}
