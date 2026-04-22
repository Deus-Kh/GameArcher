namespace ConsoleApp1
{
   
public class ConsoleRenderer : IGameRenderer
{
    public void RenderGameStart(int archerCount, int healerCount, int monsterCount)
    {
        Console.WriteLine();
        Console.WriteLine($"Game started: {archerCount} archers and {healerCount} healers vs {monsterCount} monsters.");
    }

    public void RenderRoundHeader(int round)
    {
        Console.WriteLine();
        Console.WriteLine($"Round {round}");
    }

    public void RenderStatus(IReadOnlyList<Archer> archers, IReadOnlyList<Healer> healers, IReadOnlyList<Monster> monsters)
    {
        Console.WriteLine("Monsters:");
        foreach (Monster m in monsters)
            Console.WriteLine($"{m.Name}: HP = {m.Health}");

        Console.WriteLine("Archers:");
        foreach (Archer a in archers)
            Console.WriteLine($"{a.Name}: HP = {a.Health}, Arrows = {a.Arrows}");

        Console.WriteLine("Healers:");
        foreach (Healer h in healers)
            Console.WriteLine($"{h.Name}: HP = {h.Health}");
    }

    public void RenderWinner(IReadOnlyList<Archer> archers, IReadOnlyList<Healer> healers, IReadOnlyList<Monster> monsters)
    {
        if (monsters.All(m => m.IsDead))
        {
            Console.WriteLine("The heroes win.");
            return;
        }

        if (archers.All(a => a.IsDead) && healers.All(h => h.IsDead))
        {
            Console.WriteLine("Monster wins. All heroes are defeated.");
            return;
        }

        Console.WriteLine("Monster wins. The archers ran out of arrows.");
    }

    public void RenderSkipTurn(string characterName, string reason) =>
        Console.WriteLine($"\n{characterName} skips the turn because {reason}.");

    public void RenderArcherTurnPrompt(string archerName, string targetName)
    {
        Console.WriteLine();
        Console.WriteLine($"{archerName}'s turn. Choose an attack for {targetName}:");
        Console.WriteLine("1 - Precise attack");
        Console.WriteLine("2 - Vague attack");
        Console.WriteLine("3 - Rapid attack");
    }

    public void RenderHealerAction(Healer healer, ICharacter target)
    {
        Console.WriteLine();
        healer.HealTarget(target); 
    }

    public void RenderGameEnd()
    {
        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }
}
}