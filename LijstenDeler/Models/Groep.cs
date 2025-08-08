namespace LijstenDeler.Models
{
    public class Groep
    {
        public int Id { get; set; }
        public string Naam { get; set; }

        public ICollection<Event> Events { get; set; }

        public ICollection<Groepslid> Groepsleden { get; set; }
        public DateTime AangemaaktOp { get; set; }
    }
}
