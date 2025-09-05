using CandyLandSimulator.Models;

namespace CandyLandSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            var meta = new MetaGame();
            meta.GetPlayerCount();
            meta.GetGameCount();
            meta.SetMetaPlayers(meta.PlayerCount);
            var scoreboard = new Scoreboard(meta.PlayerList);

            for (int j = 0; j < meta.GameCount; j++) 
            {
                Game game = new Game();

                for (int i = 0; i < meta.PlayerCount; i++)
                {
                    game.AddPlayer($"Player {i + 1}");
                }
                game.StartGame();

                while (!game.Players.Any(x => x.IsWinner))
                {
                    game.NextMove();
                }
                var winner = game.Players.FirstOrDefault(x => x.IsWinner);
                if (winner != null)
                {
                    scoreboard.AddWin(winner.Name);
                }
            }

            scoreboard.DisplayScoreboard();
        }
    }
}