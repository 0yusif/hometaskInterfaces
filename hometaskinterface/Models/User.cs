using hometaskinterface.İnterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace hometaskinterface.Models
{
    public class User : IAccount
    {
        private static int _idCounter = 0;

        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }

        private string _password;

        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                if (PasswordChecker(value))
                {
                    _password = value;
                }
                else
                {
                    Console.WriteLine("Password sertleri odemir!");
                }
            }
        }

        public User(string fullname, string email, string password)
        {
            _idCounter++;
            Id = _idCounter;

            Fullname = fullname;
            Email = email;

            Password = password;
        }

        public bool PasswordChecker(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsLower(c)) hasLower = true;
                if (char.IsDigit(c)) hasDigit = true;
            }

            return hasUpper && hasLower && hasDigit;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Fullname: {Fullname}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}