using Microsoft.EntityFrameworkCore;
using ortakLibrary;

namespace KomutIsleme.Controllers
{
    public class LogoDbContext : DbContext
    {
        internal object logoınfos;

        public LogoDbContext(DbContextOptions<LogoDbContext> options)
            : base(options)
        {
        }
        public DbSet<LogoInfo> LogoInfos { get; set; }
        public DbSet<query_table> QueryTables { get; set; }



    }
}
