namespace ConsoleApp1
{
    
public class ConsoleInputReader : IInputReader
{
    public IAttackStrategy ReadAttackStrategy(IAttackStrategy precise, IAttackStrategy vague, IAttackStrategy rapid)
    {
        while (true)
        {
            Console.Write("Your choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1") return precise;
            if (choice == "2") return vague;
            if (choice == "3") return rapid;

            Console.WriteLine("Enter 1, 2, or 3.");
        }
    }

    public Monster ReadMonsterTarget(IReadOnlyList<Monster> aliveMonsters)
    {
        if (aliveMonsters.Count == 1)
            return aliveMonsters[0];

        Console.WriteLine("Choose a monster to attack:");
        for (int i = 0; i < aliveMonsters.Count; i++)
            Console.WriteLine($"{i + 1} - {aliveMonsters[i].Name} (HP: {aliveMonsters[i].Health})");

        while (true)
        {
            Console.Write("Monster choice: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int idx) && idx >= 1 && idx <= aliveMonsters.Count)
                return aliveMonsters[idx - 1];

            Console.WriteLine($"Enter a number from 1 to {aliveMonsters.Count}.");
        }
    }
}
}