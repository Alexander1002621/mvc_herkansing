namespace LijstenDeler.Models
{
    public class Item
    {
        public int Id { get; set; }
        public int LijstjeId { get; set; }
        public Lijstje Lijstje { get; set; }
        public string Omschrijving { get; set; }
        public string Link { get; set; }
        public string FotoUrl { get; set; }
        public decimal Prijs { get; set; }
        public string AfgevinktDoor { get; set; }
    }
}
