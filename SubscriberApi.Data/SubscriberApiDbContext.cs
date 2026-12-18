using Microsoft.EntityFrameworkCore;

namespace SubscriberApi.Data
{
    public class SubscriberApiDbContext : DbContext
    {
        public SubscriberApiDbContext(DbContextOptions<SubscriberApiDbContext> options)
            : base(options) { }
    }
}
