using Microsoft.EntityFrameworkCore;
using StrigidaeFlightJournal.Models;

namespace StrigidaeFlightJournal.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Pilot> Pilots { get; set; }
        public DbSet<FlightEntry> FlightEntries { get; set; }

        public AppDbContext()
        {
            // При первом обращении к контексту создаём базу, если её ещё нет
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Простое подключение к SQLite-файлу в папке приложения
                optionsBuilder.UseSqlite("Data Source=StrigidaeFlightJournal.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Небольшая защита от пустых значений
            modelBuilder.Entity<Pilot>()
                .HasIndex(p => p.Login)
                .IsUnique(); // логин пилота уникален

            modelBuilder.Entity<Pilot>()
                .Property(p => p.Login)
                .IsRequired();

            modelBuilder.Entity<Pilot>()
                .Property(p => p.PasswordHash)
                .IsRequired();

            modelBuilder.Entity<FlightEntry>()
                .Property(f => f.Date)
                .IsRequired();

            modelBuilder.Entity<FlightEntry>()
                .Property(f => f.DurationHours)
                .IsRequired();
        }
    }
}
