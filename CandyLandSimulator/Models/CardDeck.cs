namespace CandyLandSimulator.Models
{
    public class CardDeck
    {
        private List<Card> Cards { get; set; }

        public CardDeck()
        {
            CreateDeck();
            Shuffle();
        }
        private void CreateDeck()
        {
            Cards = new List<Card>();
            for (int i = 1; i <= 6; i++)
            {
                if (i <= 1) //Specialty Cards
                {
                    Cards.Add(new Card() { Color = Color.Cupcake, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.IceCream, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Chocolate, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Lollipop, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.IcePop, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Star, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Gingerbread, Amount = 1 });
                }
                if (i <= 3)
                {
                    Cards.Add(new Card() { Color = Color.Green, Amount = 2 });
                    Cards.Add(new Card() { Color = Color.Blue, Amount = 2 });
                }
                if (i <= 4)
                {
                    Cards.Add(new Card() { Color = Color.Red, Amount = 2 });
                    Cards.Add(new Card() { Color = Color.Yellow, Amount = 2 });
                    Cards.Add(new Card() { Color = Color.Orange, Amount = 2 });
                    Cards.Add(new Card() { Color = Color.Purple, Amount = 2 });
                }
                if (i <= 5)
                {
                    Cards.Add(new Card() { Color = Color.Yellow, Amount = 1 });
                }
                if (i <= 6)
                {
                    Cards.Add(new Card() { Color = Color.Red, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Orange, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Blue, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Green, Amount = 1 });
                    Cards.Add(new Card() { Color = Color.Purple, Amount = 1 });
                }
            }
        }
        public void Shuffle()
        {
            Random rng = new Random();
            int length = Cards.Count;
            while (length > 1) //Cycle through each card in order
            {
                length--;
                int k = rng.Next(length + 1); //Random number 1-64
                Card value = Cards[k]; //Remove the card at that index from the deck
                Cards[k] = Cards[length]; //Take the card from the current index and place it at the randomized index
                Cards[length] = value; //Take the card from the randomized index and place it at the current index.
            }
        }

        public Card Draw()
        {
            if (!Cards.Any())
            {
                CreateDeck();
                Shuffle();
            }
            var card = Cards.First();
            Cards.RemoveAt(0);
            return card;
        }
    }
}
