namespace LijstenDeler.Models
{
    public class GedeeldMet
    {
        public int Id { get; set; }
        public int LijstjeId { get; set; }
        public Lijstje Lijstje { get; set; }
        public CustomUser Gebruiker { get; set; }
        public string GebruikerId { get; set; }
        public DateTime GedeeldOp { get; set; }
    }
}
