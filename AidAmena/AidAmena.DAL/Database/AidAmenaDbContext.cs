using AidAmena.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.DAL.Database
{
    public class AidAmenaDbContext : DbContext
    {
        public AidAmenaDbContext(DbContextOptions<AidAmenaDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AidAmenaDbContext).Assembly);

            modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();
            modelBuilder.Entity<Artisan>().Property(artisan => artisan.AvgRating).HasPrecision(18, 2);
            modelBuilder.Entity<Artisan>().Property(artisan => artisan.Balance).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(payment => payment.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(payment => payment.CommissionRate).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(payment => payment.ArtisanEarnings).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(payment => payment.PlatformRevenue).HasPrecision(18, 2);
            modelBuilder.Entity<UsedMaterial>().Property(material => material.Cost).HasPrecision(18, 2);
            modelBuilder.Entity<Customer>()
                .HasOne(customer => customer.User)
                .WithOne(user => user.Customer)
                .HasForeignKey<Customer>(customer => customer.Id)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Review>()
                .HasOne(review => review.Customer)
                .WithMany()
                .HasForeignKey(review => review.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Notification>()
                .HasOne(notification => notification.User)
                .WithMany()
                .HasForeignKey(notification => notification.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        public DbSet<AdditionalCost> AdditionalCosts { get; set; }
        public DbSet<Artisan> Artisans { get; set; }
        public DbSet<ArtisanWorkingHour> ArtisanWorkingHours { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }

        // Zeyad's entities
        public DbSet<Governorate> Governorates { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Village> Villages { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<Offer> Offers { get; set; }

        //Mostafa
    public DbSet<Complaint> Complaints { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<UsedMaterial> UsedMaterials { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}
