using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    
    public DbSet<User> Users { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Post> Posts  { get; set; }
    public DbSet<Tag> Tags  { get; set; }
    public DbSet<PostTag> PostTags  { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //  One-to-One: User - UserProfile
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)              // User has one Profile
            .WithOne(p => p.User)                // Profile belongs to one User
            .HasForeignKey<UserProfile>(p => p.UserId) // ForeignKey
            .OnDelete(DeleteBehavior.Cascade);   // Cascade delete

        // One-to-Many: User - Posts
        modelBuilder.Entity<User>()
            .HasMany(u => u.Posts)               // User has many Posts
            .WithOne(p => p.User)                // Post belongs to User
            .HasForeignKey(p => p.UserId)        // ForeignKey
            .OnDelete(DeleteBehavior.Cascade);   // Cascade delete

        //  Many-to-Many: Post - Tag (via PostTag)
        modelBuilder.Entity<PostTag>()
            .HasKey(pt => new { pt.PostId, pt.TagId }); // Composite Key

        modelBuilder.Entity<PostTag>()
            .HasOne(pt => pt.Post)
            .WithMany(p => p.PostTags)
            .HasForeignKey(pt => pt.PostId);

        modelBuilder.Entity<PostTag>()
            .HasOne(pt => pt.Tag)
            .WithMany(t => t.PostTags)
            .HasForeignKey(pt => pt.TagId);
    }
}

