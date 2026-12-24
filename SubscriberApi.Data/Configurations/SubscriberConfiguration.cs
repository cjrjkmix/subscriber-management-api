using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriberApi.Core.Entities;

namespace SubscriberApi.Data.Configurations
{
    public class SubscriberConfiguration : IEntityTypeConfiguration<Subscriber>
    {
        public void Configure(EntityTypeBuilder<Subscriber> builder)
        {
            builder.ToTable("subscribers");
            builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
            builder.Property(s => s.PhoneNumber).IsRequired();
            builder.Property(s => s.CreatedAt).HasColumnType("timestamptz");
            builder.Property(s => s.LastUpdate).HasColumnType("timestamptz");
        }
    }
}
