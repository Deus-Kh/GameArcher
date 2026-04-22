namespace ConsoleApp1
{
    public interface IGameRenderer
{
    void RenderStatus(IReadOnlyList<Archer> archers, IReadOnlyList<Healer> healers, IReadOnlyList<Monster> monsters);
    void RenderWinner(IReadOnlyList<Archer> archers, IReadOnlyList<Healer> healers, IReadOnlyList<Monster> monsters);
    void RenderRoundHeader(int round);
    void RenderSkipTurn(string characterName, string reason);
    void RenderArcherTurnPrompt(string archerName, string targetName);
    void RenderHealerAction(Healer healer, ICharacter target);
    void RenderGameStart(int archerCount, int healerCount, int monsterCount);
    void RenderGameEnd();
}

}