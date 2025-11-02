using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstractıon.Models
{
    public class Group
    {
        public string GroupNo { get; set; }
        
        public int StudentLimit { get; set; }
       
        private Student[] students;
        public Group(string groupNo, int studentLimit)
        {
            while (!CheckGroupNo(groupNo))
            {
                Console.WriteLine("Group duzgun deyil. Duzgun formada daxil edin (məs: AB123):");
                groupNo = Console.ReadLine();
            }

            while (studentLimit < 5 || studentLimit > 18)
            {
                Console.WriteLine("Student limit 5-18 arasinda olmalidir. Yeniden daxil edin:");
                int.TryParse(Console.ReadLine(), out studentLimit);
            }
           
           



            GroupNo=groupNo;   
            StudentLimit = studentLimit;
            students = new Student[0];


        }


        public bool CheckGroupNo(string groupNo)
        {
            if (groupNo.Length != 5)
                return false;
            string letters = groupNo.Substring(0, 2);
            string digits = groupNo.Substring(2, 3);
            bool isLetters = char.IsUpper(letters[0]) && char.IsUpper(letters[1]);
            bool isDigits = int.TryParse(digits, out _);

            return isLetters && isDigits;
        }
        public void AddStudent(Student student)
        {
            if (students.Length > StudentLimit)
            {
                Console.WriteLine("Limit dolub telebe elave edile bilmez.");
                return;

            }
            Student[] newArray = new Student[students.Length + 1];
            for (int i = 0; i < students.Length; i++)
            {
                newArray[i] = students[i];
            }
            newArray[students.Length] = student;
            students = newArray;
        }

        public Student GetStudent(int id)
        {
            foreach (Student s in students)
            {
                if (s.Id == id)
                    return s;


            }
            return null;

        }
        public Student[] GetAllStudents()
        {
            return students;
        }





        




    }





    
}
