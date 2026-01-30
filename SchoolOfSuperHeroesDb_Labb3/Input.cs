using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolOfSuperHeroesDb_Labb3
{
    internal class Input
    {
        public static int Choice(int min, int max)
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input) || (input<min || input>max+1))
            {
                Console.WriteLine($"Du kan bara välja ett heltal mellan {min} och {max}!");
            }
            return input;
        }

        public static bool TrueOrFalse()
        {
            int choice = Choice(1, 2);

            if (choice == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

}


