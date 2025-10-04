using App.Domain.Core.Users.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using App.Domain.Core.Products.Entities;
using App.Domain.Core.Users.StaticData;
using App.Domain.Core.Blogs.Entities;

namespace App.Infra.Data.SqlSer.EF.Common
{
    public class VCDBContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public VCDBContext(DbContextOptions<VCDBContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<User>(b =>
            {
                b.Property(u => u.Id).HasDefaultValueSql("newsequentialid()");
            });

            builder.Entity<IdentityRole<Guid>>(b =>
            {
                b.Property(u => u.Id).HasDefaultValueSql("newsequentialid()");
            });

            builder.Entity<User>()
                .Property(u => u.ShowName)
                .HasColumnType("nvarchar(32)");

            builder.Entity<User>()
                .Property(u => u.UserName)
                .HasColumnType("nvarchar(32)");

            builder.Entity<User>()
                .Property(x => x.PhoneNumber)
                .HasColumnType("nvarchar(11)");

            builder.Entity<User>()
               .Property(x => x.ImageFileName)
               .HasColumnType("nvarchar(300)");

            builder.Entity<Admin>()
                .HasOne(a => a.User)
                .WithOne(u => u.Admin)
                .HasForeignKey<Admin>(a => a.UserId);

            builder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.UserId);

            builder.Entity<Cheat>()
                .HasMany(x => x.CheatOptions)
                .WithOne(x => x.Cheat)
                .HasForeignKey(x => x.CheatId);

            builder.Entity<SubscriptionOption>()
                .HasKey(so => new { so.SubscriptionId, so.CheatOptionId });

            builder.Entity<SubscriptionOption>()
                .HasOne(so => so.Subscription)
                .WithMany(s => s.SubscriptionOptions)
                .HasForeignKey(so => so.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SubscriptionOption>()
                .HasOne(so => so.CheatOption)
                .WithMany(co => co.SubscriptionOptions)
                .HasForeignKey(so => so.CheatOptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Blog>()
                .HasMany(x => x.TagsEn)
                .WithMany(y => y.Blogs)
                .UsingEntity(u => u.ToTable("BlogTagEn"));
            builder.Entity<Blog>()
                .HasMany(x => x.TagsFa)
                .WithMany(y => y.Blogs)
                .UsingEntity(u => u.ToTable("BlogTagFa"));

            builder.Entity<IdentityRole<Guid>>().HasData(
                new IdentityRole<Guid> { Id = Guid.Parse("9ff34ebe-dcae-4dd0-99ea-59e5311e2345"), Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole<Guid> { Id = Guid.Parse("f27f9da7-84c1-4e7f-86a2-6143ce8e2c56"), Name = "Customer", NormalizedName = "CUSTOMER" }
            );

            base.OnModelCreating(builder);
        }

        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Admin> Admins { get; set; }
        public virtual DbSet<SystemSpecification> SystemSpecifications { get; set; }
        public virtual DbSet<Cheat> Cheats { get; set; }
        public virtual DbSet<CheatOption> CheatOptions { get; set; }
        public virtual DbSet<Subscription> Subscriptions { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Blog> Blogs { get; set; }
        public virtual DbSet<TagEn> TagsEn { get; set; }
        public virtual DbSet<TagFa> TagsFa { get; set; }
    }
}
