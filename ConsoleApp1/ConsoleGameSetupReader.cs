namespace ConsoleApp1
{
    public class ConsoleGameSetupReader : IGameSetupReader
    {
        public GameSetup ReadSetup()
        {
            Console.WriteLine("Configure your game:");

            int archerCount = ReadNonNegativeNumber("Enter the number of archers: ");
            int healerCount = ReadNonNegativeNumber("Enter the number of healers: ");
            int monsterCount = ReadNonNegativeNumber("Enter the number of monsters: ");

            return new GameSetup(archerCount, healerCount, monsterCount);
        }

        private static int ReadNonNegativeNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Enter a whole number greater than or equal to 0.");
            }
        }
    }
}
