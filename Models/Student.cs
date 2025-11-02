using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstractıon.Models
{
    public class Student : Interface.IPerson
        
    {
        private static int _counter = 0;
        
        public int Id { get; }
        
            
        
        public string Fullname { get; set; }
        public int Point { get; set; }

        public Student(string fullname,int point)
        {
             Id = _counter++;
            if (!string.IsNullOrWhiteSpace(fullname))
                Fullname = fullname;
            else
                Fullname = "Ad daxil edilmeyib";

            if (point > 0)
                Point = point;
            else
                Point = 0;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Fullname: {Fullname}, Point: {Point}");

        }












    }
}
