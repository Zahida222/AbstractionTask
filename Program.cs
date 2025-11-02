using Abstractıon.Models;
internal class Program
{
    static void Main(string[] args)
    {
        
        Console.WriteLine("Yeni user yaradılır...");

        Console.Write("Fullname daxil edin: ");
        string fullname = Console.ReadLine();

        Console.Write("Email daxil edin: ");
        string email = Console.ReadLine();

        Console.Write("Password daxil edin: ");
        string password = Console.ReadLine();

        User user = new User(email, password, fullname);

        Console.Clear();
        Console.WriteLine("User yaradıldı!\n");

        
        while (true)
        {
            Console.WriteLine("\n==== ESAS MENYU ====");
            Console.WriteLine("1. Show info");
            Console.WriteLine("2. Create new group");
            Console.WriteLine("0. Quit");
            Console.Write("Seçim edin: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                user.ShowInfo();
            }
            else if (choice == "2")
            {
                Console.Write("GroupNo daxil edin (məsələn: AB123): ");
                string groupNo = Console.ReadLine();

                Console.Write("Student limitini daxil edin (5-18 arası): ");
                int studentLimit;
                while (!int.TryParse(Console.ReadLine(), out studentLimit))
                {
                    Console.Write("Düzgün ədəd daxil edin: ");
                }

                Group group = new Group(groupNo, studentLimit);
                Console.WriteLine("Group yaradıldı!\n");

                
                while (true)
                {
                    Console.WriteLine("\n==== GROUP MENYU ====");
                    Console.WriteLine("1. Show all students");
                    Console.WriteLine("2. Get student by id");
                    Console.WriteLine("3. Add student");
                    Console.WriteLine("0. Quit");
                    Console.Write("Seçim edin: ");
                    string groupChoice = Console.ReadLine();

                    if (groupChoice == "1")
                    {
                        var students = group.GetAllStudents();
                        if (students.Length == 0)
                            Console.WriteLine("Qrupda hele telebe yoxdur.");
                        else
                        {
                            foreach (var s in students)
                                s.ShowInfo();
                        }
                    }
                    else if (groupChoice == "2")
                    {
                        Console.Write("Axtardığınız student id-ni daxil edin: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var student = group.GetStudent(id);
                            if (student != null)
                                student.ShowInfo();
                            else
                                Console.WriteLine("Bu id-li student tapılmadı.");
                        }
                        else
                        {
                            Console.WriteLine("Yanlış id formatı.");
                        }
                    }
                    else if (groupChoice == "3")
                    {
                        Console.Write("Fullname daxil edin: ");
                        string studentName = Console.ReadLine();

                        Console.Write("Point daxil edin: ");
                        int point;
                        while (!int.TryParse(Console.ReadLine(), out point))
                        {
                            Console.Write("Düzgün eded daxil edin: ");
                        }

                        Student newStudent = new Student(studentName, point);
                        group.AddStudent(newStudent);
                        Console.WriteLine("Telebe elave olundu!");
                    }
                    else if (groupChoice == "0")
                    {
                        Console.WriteLine("Qrup menyusundan çıxılır...");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Yanlış seçim.");
                    }
                }
            }
            else if (choice == "0")
            {
                Console.WriteLine("Proqram bitir...");
                break;
            }
            else
            {
                Console.WriteLine("Yanlış seçim.");
            }
        }
    }
}





