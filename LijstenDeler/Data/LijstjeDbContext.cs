using LijstenDeler.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LijstenDeler.Data
{
    public class LijstjeDbContext : IdentityDbContext <CustomUser>
    {
        public LijstjeDbContext(DbContextOptions<LijstjeDbContext>options) : base (options) {}
        public DbSet<CustomUser> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<GedeeldMet> GebruikersGedeeld { get; set; }
        public DbSet<Groep> Groepen { get; set; }
        public DbSet<Groepslid> GroepLeden { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Lijstje> Lijstjes { get; set; }
        public DbSet<Loting> Lotingen { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            RelationInit(modelBuilder);
        }

        private void RelationInit(ModelBuilder modelBuilder)
        {
            // User 1..* Lijstjes (eigenaar)
            modelBuilder.Entity<Lijstje>()
                .HasOne(l => l.CustomUser)
                .WithMany(u => u.Lijstjes)
                .HasForeignKey(l => l.GebruikerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lijstje 1..* Item
            modelBuilder.Entity<Item>()
                .HasOne(i => i.Lijstje)
                .WithMany(l => l.Items)
                .HasForeignKey(i => i.LijstjeId)
                .OnDelete(DeleteBehavior.Cascade);

            // <<< FIX: precision voor decimal Prijs >>>
            modelBuilder.Entity<Item>()
                .Property(i => i.Prijs)
                .HasPrecision(18, 2);

            // Lijstje ↔ gedeeld met gebruikers (many-to-many via GedeeldMet)
            modelBuilder.Entity<GedeeldMet>()
                .HasOne(g => g.Lijstje)
                .WithMany(l => l.GebruikersGedeeld)
                .HasForeignKey(g => g.LijstjeId)
                .OnDelete(DeleteBehavior.Cascade);

            // <<< FIX: voorkom multiple cascade path → geen cascade naar User >>>
            modelBuilder.Entity<GedeeldMet>()
                .HasOne(g => g.Gebruiker)
                .WithMany(u => u.GebruikersGedeeld)
                .HasForeignKey(g => g.GebruikerId)
                .OnDelete(DeleteBehavior.Restrict); // of .NoAction()

            // Uniek: zelfde gebruiker niet 2x voor hetzelfde lijstje
            modelBuilder.Entity<GedeeldMet>()
                .HasIndex(x => new { x.LijstjeId, x.GebruikerId })
                .IsUnique();

            // User ↔ Groep via Groepslid
            modelBuilder.Entity<Groepslid>()
                .HasOne(gl => gl.Groep)
                .WithMany(g => g.Groepsleden)
                .HasForeignKey(gl => gl.GroepId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Groepslid>()
                .HasOne(gl => gl.CustomUser)
                .WithMany(u => u.GroepsLeden)
                .HasForeignKey(gl => gl.CustomUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Uniek lid per groep
            modelBuilder.Entity<Groepslid>()
                .HasIndex(gl => new { gl.GroepId, gl.CustomUserId })
                .IsUnique();

            // Groep 1..* Event
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Groep)
                .WithMany(g => g.Events)
                .HasForeignKey(e => e.GroepId)
                .OnDelete(DeleteBehavior.Cascade);

            // Event 1..* Loting
            modelBuilder.Entity<Loting>()
                .HasOne(l => l.Event)
                .WithMany(e => e.Lotingen)
                .HasForeignKey(l => l.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Loting → Users (gever/ontvanger), geen cascade om multiple paths te vermijden
            modelBuilder.Entity<Loting>()
                .HasOne(l => l.OntvangerUser)
                .WithMany(u => u.LotingenAlsOntvanger)
                .HasForeignKey(l => l.OntvangerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Loting>()
                .HasOne(l => l.GeverUser)
                .WithMany(u => u.LotingenAlsGever)
                .HasForeignKey(l => l.GeverId)
                .OnDelete(DeleteBehavior.NoAction);

            // 1 koppeling per koper per event
            modelBuilder.Entity<Loting>()
                .HasIndex(l => new { l.EventId, l.GeverId })
                .IsUnique();

            // Gever mag niet zichzelf hebben
            modelBuilder.Entity<Loting>()
                .HasCheckConstraint("CK_Loting_GeverNietZichzelf", "[GeverId] <> [OntvangerId]");
        }

    }
}
