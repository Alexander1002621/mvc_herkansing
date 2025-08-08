namespace LijstenDeler.Models
{
    public class Lijstje
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Beschrijving { get; set; }
        public string GebruikerId { get; set; }
        public CustomUser CustomUser { get; set; }
        public DateTime AangemaaktOp { get; set; }
        public ICollection<GedeeldMet> GebruikersGedeeld { get; set; }
        public ICollection<Item> Items { get; set; }
        public ICollection<Groepslid> GroepsLeden { get; set; }

        // Items, Groepsleden
    }
}
