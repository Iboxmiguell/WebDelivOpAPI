using Microsoft.EntityFrameworkCore;
using WebDelivOpAPI.Models;

namespace WebDelivOpAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<DelivOpEntry> DelivOpEntries { get; set; }

        public DbSet<Client> Clients { get; set; }
    }
}
