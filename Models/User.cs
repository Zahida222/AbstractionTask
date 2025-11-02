using Abstractıon.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstractıon.Models
{
    public class User : Account, IPerson
    {
        private static int _counter = 0;
        
        public int Id { get; }
       
        public string Fullname {  get; set; }
        public string Email { get; set; }
        private string _password;
        public string Password
        {
            get { return _password; }
            set
            {
                if (PasswordChecker(value))
                    _password = value;
                else
                   
                    _password = null;
                


            }
        }
        public User(string email,string password, string fullname)
        {
            Id = _counter++;
            Email = email;
            
            Password = password;
            Fullname = fullname;
            while (true)
            {
                if (PasswordChecker(password))
                {
                    _password = password;
                    break;
                }
                else
                {
                    Console.WriteLine("sifre teleblere uygun deyil");
                    Console.Write("yeniden sifre daxil edin:");
                    password=Console.ReadLine();
                }
            }
        }
        public override bool PasswordChecker(string password)
        {
            if (password.Length < 8)
                return false;
            bool hasUpper = false;
            bool hasDigit = false;
            bool hasLower = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (char.IsLower(c)) hasLower = true;

            }
            return hasUpper && hasDigit && hasLower;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id},Fullname: {Fullname},Email: {Email},password: {Password}");
            
        }
    }

}
