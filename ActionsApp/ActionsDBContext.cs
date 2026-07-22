using Microsoft.EntityFrameworkCore;

namespace ActionsApp
{
    public class ActionsDBContext : DbContext
    {
        public ActionsDBContext(DbContextOptions<ActionsDBContext> options)
        : base(options)
        {
        }

        public DbSet<ActionLog> ActionLogs { get; set; }
    }
}
