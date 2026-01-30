namespace SchoolOfSuperHeroesDb_Labb3
{
    internal class Program
    {
        public static bool runProgram = true;
        static void Main(string[] args)
        {
            while (runProgram)
            {

                Menu.MainMenu();
                runProgram = Menu.Alternative(1, 6);
            }

        }
    }
}
