using SchoolOfSuperHeroesDb_Labb3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolOfSuperHeroesDb_Labb3
{
    internal class GradeForStudents
    {
        public static void ViewGradesFromSQL()
        {
            using (var context = new SchoolOfSuperHeroesContext())
            {
                var grades = context.View_Grades_From_Last_Month.ToList();
                Console.WriteLine($"{"Student names",-15} {"Subjects",-30} {"Score",-5} {"ScoreDate",-20} {"Teacher names",-25}");
                foreach (var grade in grades)
                {
                    // Replace PropertyName with the actual columns in your View
                    Console.WriteLine($"{grade.StudentNames,-15} {grade.Subject,-30}  {grade.Score,-5}" +
                        $" {grade.ScoreDate,-20} {grade.TeacherName,-25}");
                }
            }
        }

    }

}
