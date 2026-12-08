using AidAmena.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AidAmena.DAL.Database.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            // Customer 1 : 1 User
            builder.HasOne(c => c.User)
                   .WithOne()
                   .HasForeignKey<Customer>(c => c.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Each User can have only one Customer profile
            builder.HasIndex(c => c.UserId)
                   .IsUnique();
        }
    }
}