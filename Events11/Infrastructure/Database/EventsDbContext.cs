using Events11.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Events11.Infrastructure.Database
{
    public class EventsDbContext : DbContext
    {
        public EventsDbContext()
        {
        }

        public EventsDbContext(DbContextOptions<EventsDbContext> options): base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=LENI\\SQLEXPRESS01;Database=EventsDb;Integrated Security=True;TrustServerCertificate=True");
            }
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketType> TicketTypes { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>(builder =>
            {
                builder.OwnsOne(a => a.Price, money =>
                {
                    money.Property(m => m.Amount)
                         .HasColumnName("Price")
                         .HasColumnType("decimal(18,2)")
                         .IsRequired();
                });
            });

            modelBuilder.Entity<TicketType>(builder =>
            {
                builder.OwnsOne(a => a.Price, money =>
                {
                    money.Property(m => m.Amount)
                         .HasColumnName("Price")
                         .HasColumnType("decimal(18,2)")
                         .IsRequired();
                });
            });

        }

    }
}