using Microsoft.EntityFrameworkCore;

namespace SubscriberApi.Data
{
    public class SubscriberApiDbContext : DbContext
    {
        public SubscriberApiDbContext(DbContextOptions<SubscriberApiDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SubscriberApiDbContext).Assembly);
        }
    }
}
