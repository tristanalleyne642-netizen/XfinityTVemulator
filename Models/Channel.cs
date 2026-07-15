namespace XfinityTVEmulator.Models
{
    public class Channel
    {
        public int Number { get; set; }
        public string Name { get; set; }
        public string CurrentProgram { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}