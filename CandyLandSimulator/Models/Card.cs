namespace CandyLandSimulator.Models
{
    public class Card
    {
        public Color Color { get; set; }
        public int Amount { get; set; }

        public bool IsStandard()
        {
            return Color == Color.Red
                || Color == Color.Orange
                || Color == Color.Yellow
                || Color == Color.Green
                || Color == Color.Blue
                || Color == Color.Purple;
        }

        public bool IsSpecialty()
        {
            return Color == Color.Cupcake
                || Color == Color.IcePop
                || Color == Color.Chocolate
                || Color == Color.IceCream
                || Color == Color.Gingerbread
                || Color == Color.Star
                || Color == Color.Lollipop;
        }
    }
}
