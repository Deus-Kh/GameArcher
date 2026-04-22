using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IGameFactory factory = new CharacterFactory();
            IGameSetupReader setupReader = new ConsoleGameSetupReader();
            ITargetSelector targetSelector = new RandomTargetSelector();
            IAttackStrategy preciseAttack = new PreciseAttack();
            IAttackStrategy vagueAttack = new VagueAttack();
            IAttackStrategy rapidAttack = new RapidAttack();
            IGameRenderer renderer = new ConsoleRenderer();
            IInputReader inputReader = new ConsoleInputReader();

            GameEngine gameEngine = new GameEngine(
                factory,
                setupReader,
                targetSelector,
                preciseAttack,
                vagueAttack,
                rapidAttack,
                renderer,
                inputReader);

            gameEngine.Run();
        }
    }
}