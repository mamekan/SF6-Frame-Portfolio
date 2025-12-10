namespace SF6FrameApp1.Models
{
    public class MoveData
    {
        public string CharacterName { get; set; } = string.Empty;
        public string MoveName { get; set; } = string.Empty;
        public int? Startup { get; set; }
        public string? HitAdvantage { get; set; }
        public string? BlockAdvantage { get; set; }
    }
}