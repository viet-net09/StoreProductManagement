using Microsoft.EntityFrameworkCore;

namespace StoreProductManagement.Models;

public partial class StoreContext : DbContext
{
    public StoreContext(DbContextOptions<StoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<Product> Products { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");

            entity.HasIndex(e => e.Name, "UQ_Category_Name")
                .IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasColumnType("date")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Description).HasMaxLength(350);

            entity.Property(e => e.Image)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.Property(e => e.Status).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");

            entity.HasIndex(e => e.Name, "UQ_Product_Name")
                .IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasColumnType("date")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Description).HasMaxLength(350);

            entity.Property(e => e.Image)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.Property(e => e.SalePrice).HasDefaultValueSql("((0))");

            entity.Property(e => e.Status).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Category");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
