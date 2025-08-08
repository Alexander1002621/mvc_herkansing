namespace LijstenDeler.Models
{
    public class Groepslid
    {
        public int Id { get; set; }
        public int GroepId { get; set; }
        public Groep Groep { get; set; }
        public string CustomUserId { get; set; }
        public CustomUser CustomUser { get; set; }
        public int LijstjeId { get; set; }
        public Lijstje Lijstje { get; set; }
    }
}
