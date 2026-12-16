using Microsoft.EntityFrameworkCore;
using PalidArt.Core.Entities;
using PalidArt.Core.Entities.Common;
using PalidArt.Core.Entities.Identity;

namespace PalidArt.DAL.Context;

public class PalidArtDbContext :DbContext
{
    public PalidArtDbContext(DbContextOptions<PalidArtDbContext> options) : base(options) { }
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<UserOtp> EmailOtps { get; set; }
    public DbSet<Basket> Baskets { get; set; }
    public DbSet<BasketItem> BasketItems { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Slider> Sliders { get; set; }
    public DbSet<TeamMember> TeamMembers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<Blog> Blogs { get; set; }
    public DbSet<Testimonial> Testimonials { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<ProductTranslation> ProductTranslations => Set<ProductTranslation>();
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<ContactInfo> ContactInfos { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<RoomImage> RoomImages { get; set; }
    public DbSet<RoomHotspot> RoomHotspots { get; set; }
    public DbSet<CategoryTranslation> CategoryTranslations => Set<CategoryTranslation>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PalidArtDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    // Yeni yaradılan qeydlərdə CreatedAt doldurulmayıbsa (sifariş, əlaqə, rəy, səbət və s.) UTC vaxtını yazırıq.
    // Əks halda 0001-01-01 düşür və admin dashboard-da tarix/ay statistikası işləmir.
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditDates();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAuditDates();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditDates()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAt == default)
                    entry.Entity.CreatedAt = now;
                // Admin API ilə ortaq bazada CreatedBy sütunu məcburidir
                entry.Entity.CreatedBy ??= "customer";
            }
            else if (entry.State == EntityState.Modified)
                entry.Entity.LastModifiedAt = now;
        }
    }
    
}
