using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static rock_paper_scissors.GameRule;

namespace rock_paper_scissors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var game = new Game();
            game.Start();
        }
    }

    class Game
    {
        private int _playerScore = 0;
        private int _computerScore = 0;
        private int _round = 1;

        public Game() { }

        public void Start()
        {
            Console.WriteLine("Welcome to Rock, Paper, Scissors. Play 10 rounds and see who comes out on top :)");

            var random = new Random();

            while (_round <= 10)
            {
                Console.Write("Round {0}. Enter your choice (rock, paper, scissors): ", _round);
                string playerChoice = Console.ReadLine().ToLower();
                string computerChoice = ValidStringChoices[random.Next(ValidStringChoices.Length)];

                if (ValidStringChoices.Contains(playerChoice))
                {
                    GameMoveDecision moveResult = HandleMove(playerChoice, computerChoice);
                    Console.WriteLine(moveResult);

                    switch (moveResult.Outcome)
                    {
                        case GameMoveDecision.GameMoveOutcome.PlayerLose:
                            _computerScore++;
                            break;

                        case GameMoveDecision.GameMoveOutcome.PlayerWin:
                            _playerScore++;
                            break;

                        default:
                            break;
                    }
                    _round++;
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }
            }

            Console.WriteLine("");

            if (_playerScore == _computerScore)
            {
                Console.WriteLine("Game session finished. It was a tie. Player score: {0}, Computer score: {1}", _playerScore, _computerScore);
            }
            else if (_playerScore > _computerScore)
            {
                Console.WriteLine("Game session finished. You won. Player score: {0}, Computer score: {1}", _playerScore, _computerScore);
            }
            else
            {
                Console.WriteLine("Game session finished. You lost. Player score: {0}, Computer score: {1}", _playerScore, _computerScore);
            }


            Console.ReadLine();
        }

        private static GameMoveDecision HandleMove(string playerChoice, string computerChoice)
        {
            PossibleMove playerMove;
            PossibleMove computerMove;

            switch (playerChoice)
            {
                case "rock":
                    playerMove = PossibleMove.Rock;
                    break;

                case "paper":
                    playerMove = PossibleMove.Paper;
                    break;

                case "scissors":
                    playerMove = PossibleMove.Scissors;
                    break;

                default:
                    throw new Exception(string.Format("Couldn't resolve player from given string. Player choice: {0}", playerChoice));
            }

            switch (computerChoice)
            {
                case "rock":
                    computerMove = PossibleMove.Rock;
                    break;

                case "paper":
                    computerMove = PossibleMove.Paper;
                    break;

                case "scissors":
                    computerMove = PossibleMove.Scissors;
                    break;

                default:
                    throw new Exception(string.Format("Couldn't resolve computer move from given string. Computer choice: {0}", computerChoice));
            }

            return GameMoveDecision.DecideMove(playerMove, computerMove);
        }
    }

    class GameMoveDecision
    {
        public enum GameMoveOutcome
        {
            Tie, PlayerWin, PlayerLose
        }

        public static readonly List<GameRule> Rules = [
            new(PossibleMove.Rock, "crushes", PossibleMove.Scissors),
            new(PossibleMove.Paper, "covers", PossibleMove.Rock),
            new(PossibleMove.Scissors, "cuts", PossibleMove.Paper),
       ];

        public readonly GameMoveOutcome Outcome;

        private readonly GameRule? _resolvedRule;

        private GameMoveDecision(GameMoveOutcome outcome, GameRule? resolvedRule)
        {
            Outcome = outcome;
            _resolvedRule = resolvedRule;
        }

        public static GameMoveDecision DecideMove(PossibleMove playerMove, PossibleMove computerMove)
        {
            if (playerMove == computerMove)
            {
                return new GameMoveDecision(GameMoveOutcome.Tie, null);
            }

            GameRule? rule = Rules.FirstOrDefault(r => r.WinnerMove == playerMove && r.LoserMove == computerMove);
            if (rule != null)
            {
                return new GameMoveDecision(GameMoveOutcome.PlayerWin, rule);
            }

            rule = Rules.FirstOrDefault(r => r.WinnerMove == computerMove && r.LoserMove == playerMove);
            if (rule != null)
            {
                return new GameMoveDecision(GameMoveOutcome.PlayerLose, rule);
            }

            throw new Exception(string.Format("Could not find an outcome for given move. Player: {0} and Computer: {1}", Enum.GetName(playerMove), Enum.GetName(computerMove)));
        }

        public override string ToString()
        {
            switch (Outcome)
            {
                case GameMoveOutcome.Tie:
                    return "It's a tie!";

                case GameMoveOutcome.PlayerLose:
                    return string.Format("{0}. You lost!", _resolvedRule);

                case GameMoveOutcome.PlayerWin:
                    return string.Format("{0}. You won!", _resolvedRule);

                default:
                    return "Something went wrong and nothing happened??";
            }
        }
    }

    class GameRule
    {
        public static readonly string[] ValidStringChoices = ["rock", "paper", "scissors"];

        public enum PossibleMove
        {
            Rock, Paper, Scissors
        }

        public PossibleMove WinnerMove { get; private set; }
        public PossibleMove LoserMove { get; private set; }
        private string WinningPhrase { get; set; }

        public GameRule(PossibleMove winnerMove, string winningPhrase, PossibleMove loserMove)
        {
            WinnerMove = winnerMove;
            LoserMove = loserMove;
            WinningPhrase = winningPhrase;
        }

        public override string ToString()
        {
            return string.Format("{0} {1} {2}", WinnerMove, WinningPhrase, LoserMove);
        }
    }
}
