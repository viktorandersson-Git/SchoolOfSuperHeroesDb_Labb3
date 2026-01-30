using SchoolOfSuperHeroesDb_Labb3.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SchoolOfSuperHeroesDb_Labb3
{
    internal class Menu
    {
        
        public static void MainMenu()
        {
            Console.WriteLine("\tSkolmenu");
            Console.WriteLine("1. Hämta alla elever. ");
            Console.WriteLine("2. Hämta elever från en klass. ");
            Console.WriteLine("3. Hämta betyg. ");
            Console.WriteLine("4. Hämta all personal. ");
            Console.WriteLine("5. Lägg till personal. ");
            Console.WriteLine("6. Stäng ner");
        }


        public static bool Alternative(int min, int max)
        {
            int input = Input.Choice(min, max);
            
            switch (input)
            {
                case 1:
                    Console.Clear();
                    Students.FetchAllStudents();
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 2:
                    Console.Clear();
                    Students.FetchStudentInClass(); 
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 3:
                    Console.Clear();
                    GradeForStudents.ViewGradesFromSQL();
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 4:
                    Console.Clear();
                    Staffs.StaffList();
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 5:
                    Console.Clear();
                    Staffs.AddStaff(); // inte klar
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 6:
                    Console.Clear();
                    return false;                   
                    
                default:
                    return true;
                


            }
            return true;
        }
    }
}
