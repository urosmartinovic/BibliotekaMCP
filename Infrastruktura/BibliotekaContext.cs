using Application;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastruktura
{
    public class BibliotekaContext:DbContext,IBibliotekaContext
    {
        public BibliotekaContext() { }
        public BibliotekaContext(DbContextOptions<BibliotekaContext> options) : base(options) { }

        public DbSet<Knjiga> Knjige => Set<Knjiga>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;Initial Catalog=BibliotekaMcpDb;Integrated Security=True;");

            }

            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Knjiga>().HasData(
                new Knjiga { Id = 1, Naslov = "C# 12 i .NET 8 u praksi", Autor = "Marko Marković", Oblast = ".NET", GodinaIzdanja = 2024, brPrimeraka = 3, dostupnoPrimeraka = 2 },
                new Knjiga { Id = 2, Naslov = "ASP.NET Core Mikroservisi", Autor = "Jelena Jovanović", Oblast = ".NET", GodinaIzdanja = 2023, brPrimeraka = 2, dostupnoPrimeraka = 0 },
                new Knjiga { Id = 3, Naslov = "Uvod u relacione baze podataka", Autor = "Petar Petrović", Oblast = "Baze podataka", GodinaIzdanja = 2021, brPrimeraka = 4, dostupnoPrimeraka = 4 },
                new Knjiga { Id = 4, Naslov = "Čist kod", Autor = "Robert C. Martin", Oblast = "Softversko inženjerstvo", GodinaIzdanja = 2018, brPrimeraka = 5, dostupnoPrimeraka = 1 }


                );

            
        }



    }
}
