using System.ComponentModel;
using System.Data.Common;
using System.Runtime.InteropServices;
using Labb3SchoolApp.Data;
using Labb3SchoolApp.Models;





class Program
{
    static void Main(string[] args)
    {


     while (true)
    {
        Console.WriteLine();
        Console.WriteLine("=== SKOLANS MENY ===");
        Console.WriteLine("1. Hämta alla studenter");
        Console.WriteLine("2. Hämta alla studenter i en viss klass");
        Console.WriteLine("3. Lägg till ny student");
        Console.WriteLine("4. Hämta personal");
        Console.WriteLine("5. Lägg till ny personal");
        Console.WriteLine("0. Avsluta");
        Console.Write("Välj ett alternativ: ");

        if (!int.TryParse(Console.ReadLine(), out int Choice))
            {
                Console.WriteLine("Ogiltigt val skriv en siffra.");
                continue;
            }
        
        
        
        switch(Choice)
        {
            case 1:
                GetAllStudents();
                break;
            case 2:
                 ShowClassesThanStudentsInClass();
                 break;
            case 3:
                 AddNewStudent();
                 break;
            case 4:
                SeeAllEmployesOrRole();
                break;
            case 5:
                AddEmployee();
                break;
            case 0:
                Console.WriteLine("Exiting the program.");
                return;
            default:
                Console.WriteLine("Ogiltigt val. Välj mellan 0 och 5.");
                break;
        }

        void GetAllStudents()
        {

            using var db = new SchoolDbContext();
            var students = db.Students.ToList();

            
            Console.WriteLine("Sortera på:");
            Console.WriteLine("1 = Förnamn");
            Console.WriteLine("2 = Efternamn");
            if (!int.TryParse(Console.ReadLine(), out int sortChoice) ||
                (sortChoice != 1 && sortChoice != 2))
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            Console.WriteLine("Ordning:");
            Console.WriteLine("1 = Stigande (A-Ö)");
            Console.WriteLine("2 = Fallande (Ö-A)");
            if (!int.TryParse(Console.ReadLine(), out int directionChoice) ||
                (directionChoice != 1 && directionChoice != 2))
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            

            if (sortChoice == 1 && directionChoice == 1)
                students = db.Students.OrderBy(s => s.Firstname).ToList();
            else if (sortChoice == 1 && directionChoice == 2)
                students = db.Students.OrderByDescending(s => s.Firstname).ToList();
            else if (sortChoice == 2 && directionChoice == 1)
                students = db.Students.OrderBy(s => s.Lastname).ToList();
            else
                students = db.Students.OrderByDescending(s => s.Lastname).ToList();

            foreach (var student in students)
            {
                Console.WriteLine($"{student.Firstname} {student.Lastname}");
            }
        }



        void ShowClassesThanStudentsInClass()
        {
            using var db = new SchoolDbContext();
            var classes = db.Classes.ToList();
            Console.WriteLine($"Klasser: ");
            foreach(var c in classes)
            {
                Console.WriteLine($"{c.ClassId}|{c.ClassName}" );
            }
            Console.WriteLine("Vilken klass vill du välja att se alla studenter för?");
             int.TryParse(Console.ReadLine(), out int choice1);

             var students = db.Students.Where(s => s.ClassId == choice1).ToList();
            foreach(var s in students )
            {
                Console.WriteLine($"{s.Firstname} {s.Lastname}");
            }
             
                
        }

        void AddNewStudent()
        {
            using var db = new SchoolDbContext();
            Console.WriteLine($"Förnamn studenten du vill lägga till?");
            string firstName = Console.ReadLine() ?? "";
            Console.WriteLine($"Efternmamn studenten du vill lägga till?");
            string lastName = Console.ReadLine() ?? "";

            Console.WriteLine($"Personnummer?:");
            string personalNumber = Console.ReadLine() ?? "";



            Console.WriteLine($"Klasser:");
            var classes = db.Classes.ToList();
            foreach(var c in classes)
            {
                Console.WriteLine($"{c.ClassId} |{c.ClassName}");
            }

             Console.WriteLine($"Ange nummret till din klass");
            if (int.TryParse(Console.ReadLine(), out int classId))
            {
                Student newstudent = new Student()
                {
                    Firstname = firstName,
                    Lastname = lastName,
                    PersonalNumber = personalNumber,
                    ClassId = classId
                };


                db.Students.Add(newstudent);
                db.SaveChanges();
                Console.WriteLine($"Studenten {firstName} {lastName} har lagts till i klassen.");
            }
        }


        void SeeAllEmployesOrRole()
            {
                using var db = new SchoolDbContext();

                Console.WriteLine($"Vill du se alla anställda tryck 1. Vill du se en viss roll av anställda tryck 2");
                int.TryParse(Console.ReadLine(), out int Choice2);
                if (Choice2 == 1)
                {
                    var employees = db.Employees.ToList();

                    foreach(var emp in employees)
                    {
                        Console.WriteLine($"{emp.EmployeeRole}, {emp.Firstname}");
                    }
                }
                if (Choice2 == 2)
                {
                    Console.WriteLine($"Vilken roll vill du se?: 1 = Lärare, 2 = Admin, 3 = Rektor");

                    int.TryParse(Console.ReadLine(), out int Choice3);

                    if (Choice3 == 1)
                    {
                        var Teachers = db.Employees.Where(e => e.EmployeeRole == "Lärare").ToList();

                        foreach(var teacher in Teachers)
                        {
                            Console.WriteLine($"{teacher.Firstname}, {teacher.Lastname}");
                        }
                    }
                    if (Choice3 == 2)
                    {
                        var Admin = db.Employees.Where(e => e.EmployeeRole == "Admin").ToList();

                        foreach(var admin in Admin )
                        {
                            Console.WriteLine($"{admin.Firstname}, {admin.Lastname}");
                        }


                    }
                    if (Choice3 == 3)
                    {
                        var Rectors = db.Employees.Where(e => e.EmployeeRole == "Rektor");

                        foreach(var rector in Rectors)
                        {
                            Console.WriteLine($"{rector.Firstname}, {rector.Lastname}");
                        }
                    }
                
                }
            }
        
    


        void AddEmployee()
            {

                using var db = new SchoolDbContext();

                Console.WriteLine($"Vad för förnamn?:");
                string firstName = Console.ReadLine() ?? "";
                Console.Write("Vad för efternamn?:");
                string lastName = Console.ReadLine() ?? "";
                Console.WriteLine("Vad för roll har den anställda");
                string employeeRole = Console.ReadLine() ?? "";



                Employee employee = new Employee()
                {
                    Firstname = firstName,
                    Lastname = lastName,
                    EmployeeRole = employeeRole
                };
                db.Employees.Add(employee);
                db.SaveChanges();
                Console.WriteLine($"Anställda {firstName} {lastName} med rollen {employeeRole} har lagts till.");
            }
       }
    } 
}    

