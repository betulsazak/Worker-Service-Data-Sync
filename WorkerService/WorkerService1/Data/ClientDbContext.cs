// Data/ClientDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace WorkerService1.Data
{
    public class ClientDbContext : DbContext
    {
        public ClientDbContext(DbContextOptions<ClientDbContext> options) : base(options) { }

        public DbSet<ClientInfo> Clients { get; set; }
    }
}