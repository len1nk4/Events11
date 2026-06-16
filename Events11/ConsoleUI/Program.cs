using Events11.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Events11.ConsoleUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<EventsDbContext>()
    .UseSqlServer(
        "Server=(localdb)\\MSSQLLocalDB;Database=Events11Db;Trusted_Connection=True;TrustServerCertificate=True")
    .Options;

            var context = new EventsDbContext(options);
        }
    }
}
