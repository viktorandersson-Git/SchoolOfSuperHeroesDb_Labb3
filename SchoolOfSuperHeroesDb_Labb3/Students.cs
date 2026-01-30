using SchoolOfSuperHeroesDb_Labb3.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SchoolOfSuperHeroesDb_Labb3
{

    internal class Students
    {
        public static void FetchStudentInClass()
        {
            Console.WriteLine("Vilken klasslista vill du se?");
            using (var context = new SchoolOfSuperHeroesContext())
            {
                var classList = context.Classes.ToList();
                
                foreach (var Class in classList)
                {                    
                    
                    Console.WriteLine($"{Class.Id}. {Class.ClassName}");
                }
                int classId = Input.Choice(1, 6);

                var classListWithStudent = context.Students
                    .Where( s => s.ClassId == classId
                    )
                    .ToList();
                var selectedClass = classList.FirstOrDefault(c => c.Id == classId);
                Console.WriteLine($"{selectedClass.ClassName}");
                Console.WriteLine("___________________");
                
                foreach (var student in classListWithStudent)
                {
                    Console.WriteLine($"{student.FirstName,-8} {student.LastName,-8}");
                }

            }


        }

        public static void FetchAllStudents()
        {
            using (var context = new SchoolOfSuperHeroesContext())
            {
                Console.WriteLine("Vill du sortera på för- eller efternamn?");
                Console.WriteLine("1. Förnamn");
                Console.WriteLine("2. Efternamn");
                var choiceName = Input.TrueOrFalse();
                Console.WriteLine("Stigande eller fallande? ");
                Console.WriteLine("1. Fallande");
                Console.WriteLine("2. Stigande");
                var sortingName = Input.TrueOrFalse();



                if (choiceName == true && sortingName == true)
                {
                    var studentList = context.Students.OrderBy(s => s.FirstName).ToList();
                    Console.WriteLine($"{"Förnamn",-8} Efternamn");
                    foreach (var student in studentList)
                    {
                        Console.WriteLine($"{student.FirstName,-8} {student.LastName}");
                    }
                }
                else if (choiceName == true && sortingName == false)
                {
                    var studentList = context.Students.OrderByDescending(s => s.FirstName).ToList();
                    Console.WriteLine($"{"Förnamn",-8} Efternamn");
                    foreach (var student in studentList)
                    {
                        Console.WriteLine($"{student.FirstName,-8} {student.LastName}");
                    }
                }
                else if (choiceName == false && sortingName == true)
                {
                    var studentList = context.Students.OrderBy(s => s.LastName).ToList();
                    Console.WriteLine($"{"Förnamn",-8} Efternamn");
                    foreach (var student in studentList)
                    {
                        Console.WriteLine($"{student.FirstName,-8} {student.LastName}");
                    }
                }
                else
                {
                    var studentList = context.Students.OrderByDescending(s => s.LastName).ToList();
                    Console.WriteLine($"{"Förnamn",-8} Efternamn");
                    foreach (var student in studentList)
                    {
                        Console.WriteLine($"{student.FirstName,-8} {student.LastName}");
                    }
                }
            }
        }
    }
}
