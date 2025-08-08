namespace LijstenDeler.Models
{
    public class Event
    {
        public int Id { get; set; }
        public int GroepId { get; set; }
        public Groep Groep { get; set; }
        public int Naam { get; set; }
        public DateTime Datum { get; set; }
        public bool LotenActief { get; set; }

        public Lijstje Lijstje { get; set; }
        public ICollection<Loting> Lotingen { get; set; }


        // Lotingen
    }
}
