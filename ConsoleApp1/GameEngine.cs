namespace ConsoleApp1
{
   
public class GameEngine
{
    private readonly IGameFactory _factory;
    private readonly IGameSetupReader _setupReader;
    private readonly ITargetSelector _targetSelector;
    private readonly IAttackStrategy _preciseAttack;
    private readonly IAttackStrategy _vagueAttack;
    private readonly IAttackStrategy _rapidAttack;
    private readonly IGameRenderer _renderer;
    private readonly IInputReader _inputReader;

    public GameEngine(
        IGameFactory factory,
        IGameSetupReader setupReader,
        ITargetSelector targetSelector,
        IAttackStrategy preciseAttack,
        IAttackStrategy vagueAttack,
        IAttackStrategy rapidAttack,
        IGameRenderer renderer,
        IInputReader inputReader)
    {
        _factory = factory;
        _setupReader = setupReader;
        _targetSelector = targetSelector;
        _preciseAttack = preciseAttack;
        _vagueAttack = vagueAttack;
        _rapidAttack = rapidAttack;
        _renderer = renderer;
        _inputReader = inputReader;
    }

    public void Run()
    {
        GameSetup setup = _setupReader.ReadSetup();
        List<Archer> archers = _factory.CreateArchers(setup.ArcherCount);
        List<Healer> healers = _factory.CreateHealers(setup.HealerCount);
        List<Monster> monsters = _factory.CreateMonsters(setup.MonsterCount);
        List<ICharacter> allies = archers.Cast<ICharacter>().Concat(healers).ToList();
        int round = 1;

        _renderer.RenderGameStart(archers.Count, healers.Count, monsters.Count);

        while (!IsGameOver(archers, healers, monsters))
        {
            _renderer.RenderRoundHeader(round);
            _renderer.RenderStatus(archers, healers, monsters);

            foreach (Archer archer in archers.Where(a => !a.IsDead))
            {
                if (monsters.All(m => m.IsDead)) break;
                ExecuteArcherTurn(archer, monsters);
            }

            foreach (Healer healer in healers.Where(h => !h.IsDead))
            {
                if (IsGameOver(archers, healers, monsters)) break; // ← check real game-over, not monster deaths
                ExecuteHealerTurn(healer, allies);
            }

            if (IsGameOver(archers, healers, monsters)) break;

            foreach (Monster monster in monsters.Where(m => !m.IsDead))
            {
                if (allies.All(a => a.IsDead)) break; // ← explicit mid-loop ally death check
                ICharacter? target = _targetSelector.SelectTarget(allies);
                if (target is null) break;
                monster.Attack(target);
            }

            round++;
        }

        _renderer.RenderStatus(archers, healers, monsters);
        _renderer.RenderWinner(archers, healers, monsters);
        _renderer.RenderGameEnd();
    }

    private void ExecuteArcherTurn(Archer archer, List<Monster> monsters)
    {
        if (archer.Arrows <= 0)
        {
            _renderer.RenderSkipTurn(archer.Name, "there are no arrows left");
            return;
        }

        List<Monster> aliveMonsters = monsters.Where(m => !m.IsDead).ToList();
        Monster target = _inputReader.ReadMonsterTarget(aliveMonsters);

        _renderer.RenderArcherTurnPrompt(archer.Name, target.Name);
        IAttackStrategy strategy = _inputReader.ReadAttackStrategy(_preciseAttack, _vagueAttack, _rapidAttack);
        archer.Attack(target, strategy);
    }

    private void ExecuteHealerTurn(Healer healer, List<ICharacter> allies)
    {
        ICharacter? target = allies
            .Where(c => !c.IsDead && c.Health < c.MaxHealth)
            .OrderBy(c => c.Health)
            .FirstOrDefault();

        if (target is null)
        {
            _renderer.RenderSkipTurn(healer.Name, "everyone is at full health");
            return;
        }

        _renderer.RenderHealerAction(healer, target);
    }

    private static bool IsGameOver(List<Archer> archers, List<Healer> healers, List<Monster> monsters)
    {
        bool allMonstersDead = monsters.All(m => m.IsDead);
        bool allAlliesDead = archers.All(a => a.IsDead) && healers.All(h => h.IsDead);

        
        List<Archer> aliveArchers = archers.Where(a => !a.IsDead).ToList();
        bool outOfArrows = aliveArchers.Any() && aliveArchers.All(a => a.Arrows == 0);

        return allMonstersDead || allAlliesDead || outOfArrows;
    }
}
}
