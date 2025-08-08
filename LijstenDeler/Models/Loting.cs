namespace LijstenDeler.Models
{
    public class Loting
    {
        public int Id { get; set; }
        public string GeverId { get; set; }
        public CustomUser GeverUser { get; set; }
        public string OntvangerId { get; set; }
        public CustomUser OntvangerUser { get; set; }
        public int EventId { get; set; }

        public Event Event { get; set; }

    }
}
