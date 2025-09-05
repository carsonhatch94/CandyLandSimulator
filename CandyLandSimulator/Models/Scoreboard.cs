namespace CandyLandSimulator.Models
{
    public class Scoreboard
    {
        public List<(Player Player, int Wins)> PlayerScores { get; set; }

        public Scoreboard()
        {
            PlayerScores = new List<(Player Player, int Wins)>();
        }

        public Scoreboard(List<Player> players) : this()
        {
            foreach (var player in players)
            {
                PlayerScores.Add((player, 0));
            }
        }

        public void AddWin(string playerName)
        {
            for (int i = 0; i < PlayerScores.Count; i++)
            {
                if (PlayerScores[i].Player.Name == playerName)
                {
                    PlayerScores[i] = (PlayerScores[i].Player, PlayerScores[i].Wins + 1);
                    break;
                }
            }
        }

        public void DisplayScoreboard()
        {
            Console.WriteLine("=== SCOREBOARD ===");
            Console.WriteLine();
            for (int i = 0; i < PlayerScores.Count; i++)
            {
                Console.WriteLine($"{PlayerScores[i].Player.Name} --- {PlayerScores[i].Wins}");
            }

            var sortedScores = PlayerScores.OrderByDescending(x => x.Wins);
        }

    }
}