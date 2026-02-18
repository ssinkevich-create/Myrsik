using System;
using Microsoft.EntityFrameworkCore;
using Myrsik.Data.Models;
using System.Threading;
using EntityFrameworkCore.Triggers;
using System.Threading.Tasks;
using Myrsik.Data.Interfaces;

namespace Myrsik.Data.Context
{
    public class DataContext : DbContext
    {
        private readonly IIdentificationService _identificationService;

        public DataContext(DbContextOptions<DataContext> options, IIdentificationService identificationService)
            : base(options)
        {
            _identificationService = identificationService;
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductHistory> ProductHistory { get; set; }
        public DbSet<PeriodPrice> PeriodPrices { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<File> Files { get; set; }
        public DbSet<OrderRequest> OrderRequests { get; set; }
        public DbSet<OrderComment> OrderComments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderHistory> OrderHistory { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<OrderProductPrice> OrderProductPrices { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            SetTriggers();

            builder.Entity<UserRoles>()
               .HasKey(t => new { t.Id, t.UserId });

            builder.Entity<UserRoles>()
                .HasOne(u => u.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(u => u.UserId);

            builder.Entity<UserRoles>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(r => r.Id);

            builder.Entity<Product>().HasIndex(p => p.SeoUrl).IsUnique();
            builder.Entity<Product>().HasIndex(p => p.Name);

            builder.Entity<Category>().HasIndex(c => c.SeoUrl).IsUnique();

            builder.Entity<OrderComment>().HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<OrderRequest>().HasOne(c => c.Product).WithMany().HasForeignKey(c => c.ProductId).OnDelete(DeleteBehavior.Restrict);
            

            //builder.Entity<Product>()
            //    .HasMany(p => p.Prices)
            //    .WithOne()
            //    .HasForeignKey(pr => pr.ProductId);

            //builder.Entity<Product>().Property(p => p.CreatedDate).ValueGeneratedOnAdd().HasDefaultValueSql("getdate()");
            //builder.Entity<Product>().Property(p => p.UpdatedDate).ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("getdate()");

            base.OnModelCreating(builder);

        }

        public override Int32 SaveChanges()
        {
            return this.SaveChangesWithTriggers(base.SaveChanges, acceptAllChangesOnSuccess: true);
        }
        public override Int32 SaveChanges(Boolean acceptAllChangesOnSuccess)
        {
            return this.SaveChangesWithTriggers(base.SaveChanges, acceptAllChangesOnSuccess);
        }
        public override Task<Int32> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            return this.SaveChangesWithTriggersAsync(base.SaveChangesAsync, acceptAllChangesOnSuccess: true, cancellationToken: cancellationToken);
        }
        public override Task<Int32> SaveChangesAsync(Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken = default(CancellationToken))
        {
            return this.SaveChangesWithTriggersAsync(base.SaveChangesAsync, acceptAllChangesOnSuccess, cancellationToken);
        }

        private void SetTriggers()
        {
            Triggers<ITrackable>.Inserting += entry =>
            {
                entry.Entity.EditedById = _identificationService.GetUserId();
            };
            Triggers<ITrackable>.Updating += entry =>
            {
                entry.Entity.EditedById = _identificationService.GetUserId();
            };
        }
    }

}
