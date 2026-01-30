using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolOfSuperHeroesDb_Labb3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolOfSuperHeroesDb_Labb3
{
    internal class Staffs

    {
        public static void AddStaff()
        {
            Console.WriteLine("Vad har personen för förnamn?: ");
            string firstName = Console.ReadLine();
            Console.WriteLine("Vad har personen för Efternamn?: ");
            string lastName = Console.ReadLine();
            Console.WriteLine($"Vilken roll ska {firstName} ha? (svara med heltal)");
            Staffs.GetRoleIdFromUser();
            int RoleId = Input.Choice(1, 8);
            using (var context = new SchoolOfSuperHeroesContext())
            {
                var newStaff = new Staff
                {
                    FirstName = firstName,
                    LastName = lastName,
                    RoleId = RoleId
                };
                context.Staff.Add(newStaff);
                context.SaveChanges();

            }
        }

        public static void GetRoleIdFromUser()
        {
            using (var context = new SchoolOfSuperHeroesContext())
            {
                var roleList = context.Roles.ToList();
                foreach (var role in roleList)
                {
                    Console.WriteLine(value: $"{role.Id}. {role.RoleName}");
                }
            }
        }

        public static void StaffList()
        {
            using (var context = new SchoolOfSuperHeroesContext())
            {

                Console.WriteLine("Vilken roll vill du söka efter?");
                string userSearch = Console.ReadLine();


                var results = context.Database
                    .SqlQuery<StaffRoleResult>($"EXEC SearchRole @Role = {userSearch}")
                    .ToList();

                foreach (var item in results)
                {
                    Console.WriteLine($"{item.Name} - {item.RoleName}");
                }
            }
        }
        public class StaffRoleResult
        {
            public string Name { get; set; }      // Matches SQL column 'Name'
            public string RoleName { get; set; }  // Matches SQL column 'RoleName'
        }
    }
}
