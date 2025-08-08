using Microsoft.AspNetCore.Identity;

namespace LijstenDeler.Models
{
    public class CustomUser : IdentityUser
    {
        public string Id { get; set; }
        public string Naam { get; set; }
        public string Voornaam { get; set; }
        public DateTime Geboortedatum { get; set; }
        public string Geslacht { get; set; }
        public DateTime AanmaakDatum { get; set; }
        public string TokenWachtwoord { get; set; }

        public ICollection<GedeeldMet> GebruikersGedeeld { get; set; }
        public ICollection<Groepslid> GroepsLeden { get; set; }
        public ICollection<Lijstje> Lijstjes { get; set; }
        public ICollection<Loting> LotingenAlsOntvanger { get; set; }
        public ICollection<Loting> LotingenAlsGever { get; set; }




        // Groepsleden, lotingen, lijtjes, gedeeltmetjes
    }
}
