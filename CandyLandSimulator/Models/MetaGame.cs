namespace CandyLandSimulator.Models
{
    public class MetaGame
    {
        public int PlayerCount { get; set; }
        public int GameCount { get; set; }
        public List<Player> PlayerList { get; set; }

        public void GetPlayerCount()
        {
            int playerCount;
            while (true)
            {
                Console.WriteLine("Enter 2, 3, or 4 players");
                string input = Console.ReadLine();

                if (int.TryParse(input, out playerCount) && (playerCount == 2 || playerCount == 3 || playerCount == 4))
                {
                    PlayerCount = playerCount;
                    return;
                }

                Console.WriteLine("Please submit a valid player count; options are 2, 3, or 4.");
            }
        }

        public void GetGameCount()
        {
            int gameCount;
            while (true)
            {
                Console.WriteLine("Enter number of games to simulate");
                string input = Console.ReadLine();

                if (int.TryParse(input, out gameCount))
                {
                    GameCount = gameCount;
                    return;
                }

                Console.WriteLine("Please submit a valid number.");
            }
        }

        public void SetMetaPlayers(int count)
        {
            var playerList = new List<Player>();
            for (int i = 0; i < count; i++)
            {
                playerList.Add(new Player() { Name = $"Player {i + 1}" });
            }

            PlayerList = playerList;
        }
    }
}
