namespace CandyLandSimulator.Models
{
    public class BoardSpace
    {
        public Color Color { get; set; }
        public int Location { get; set; }
        public bool IsLicorice { get; set; }
        public int? ShortcutDestination { get; set; }
    }
}
