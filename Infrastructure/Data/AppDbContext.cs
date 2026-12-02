using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : IdentityUserContext<ApplicationUser, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Ad> Ads => Set<Ad>();
    public DbSet<CarDetails> CarDetails => Set<CarDetails>();
    public DbSet<PropertyDetails> PropertyDetails => Set<PropertyDetails>();
    public DbSet<JobDetails> JobDetails => Set<JobDetails>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(user => user.PhoneNumber).HasColumnName("Phone");
            entity.Property(user => user.PhoneNumberConfirmed).HasDefaultValue(false);
        });
        modelBuilder.Entity<Category>().HasData(
    new Category
    {
        Id = 1,
        Name = "Cars",
        Slug = "cars"
    },
    new Category
    {
        Id = 2,
        Name = "Property",
        Slug = "property"
    },
    new Category
    {
        Id = 3,
        Name = "Jobs",
        Slug = "jobs"
    }
);

        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.PhoneNumber)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasOne(c => c.Parent)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ad>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ad>()
            .HasOne(a => a.Category)
            .WithMany(c => c.Ads)
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CarDetails>()
            .HasOne(c => c.Ad)
            .WithOne(a => a.CarDetails)
            .HasForeignKey<CarDetails>(c => c.AdId);

        modelBuilder.Entity<PropertyDetails>()
            .HasOne(p => p.Ad)
            .WithOne(a => a.PropertyDetails)
            .HasForeignKey<PropertyDetails>(p => p.AdId);

        modelBuilder.Entity<JobDetails>()
            .HasOne(j => j.Ad)
            .WithOne(a => a.JobDetails)
            .HasForeignKey<JobDetails>(j => j.AdId);

        modelBuilder.Entity<Favorite>()
            .HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Favorite>()
            .HasOne(f => f.Ad)
            .WithMany()
            .HasForeignKey(f => f.AdId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Favorite>()
            .HasIndex(f => new { f.UserId, f.AdId })
            .IsUnique();

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany()
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Ad)
            .WithMany()
            .HasForeignKey(m => m.AdId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
