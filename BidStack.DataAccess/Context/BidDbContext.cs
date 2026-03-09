using Microsoft.EntityFrameworkCore;
using BidStack.Domain.Entities;
using BidStack.Domain.Enums;

namespace BidStack.DataAccess.Context;

public class BidDbContext : DbContext
{
    public BidDbContext(DbContextOptions<BidDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Auction> Auctions => Set<Auction>();
    public DbSet<Bid> Bids => Set<Bid>();
    public DbSet<Product> Products => Set<Product>();   
    public DbSet<Payment> Payments => Set<Payment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Configuración de la entidad User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Fullname).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.IsActive).IsRequired();
        });

        // Configuración de la entidad Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Description).IsRequired();
            entity.Property(p => p.BasePrice).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(p => p.Category).HasMaxLength(100);
            entity.Property(p => p.ImageUrl).HasMaxLength(500);
            // Configuración de la relación User y Product
            entity.HasOne(p => p.Seller)
                .WithMany(e => e.Products)
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice único compuesto: número de camiseta único por equipo
            entity.HasIndex(p => new { p.SellerId, p.Id })
            .IsUnique();


        });
        // Configuración de la entidad Payment
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(pa => pa.Id);
            entity.Property(pa => pa.AuctionId).IsRequired();
            entity.Property(pa => pa.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(pa => pa.Status).IsRequired().HasMaxLength(50);
            entity.Property(pa => pa.PaymentDate);
            entity.Property(pa => pa.TransactionId).HasMaxLength(100);

            // Configuración de la relación User y Payment
            entity.HasOne(pa => pa.User)
                .WithMany(e => e.Payments)
                .HasForeignKey(pa => pa.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Índice único compuesto [Preguntar]
            entity.HasIndex(pa => pa.UserId);
            /*entity.HasIndex(pa => new { pa.User, pa.Id })  pa.User Crea otra propiedad de navegación en Payment -> cambiar por pa.UserId, pa.Id (ya es reduntante) -> queda
             * entity.HasIndex(pa => pa.UserId); (Es simple)
            entity.HasIndex(pa => new { pa.UserId, pa.Status }); EJEMPLO DE COMPUESTO (Por sin  lo necesitamos)
            .IsUnique();
            */
            //Configuración de la relación de Payment con Auction
            entity.HasOne(pa => pa.Auction)
            .WithOne(a => a.Payment)
            .HasForeignKey<Payment>(pa => pa.AuctionId)
            .OnDelete(DeleteBehavior.NoAction);

            //Configuración de la relación de Payment con Bid
            entity.HasOne(pa => pa.Bid)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(pa => pa.BidId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuración de la entidad Auction
        modelBuilder.Entity<Auction>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.ProductId).IsRequired();
            entity.Property(a => a.SellerId).IsRequired();
            entity.Property(a => a.StartingPrice).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(a => a.CurrentPrice).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(a => a.MinimumBidIncrement).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(a => a.StartTime).IsRequired();
            entity.Property(a => a.EndTime).IsRequired();
            entity.Property(a => a.Status).IsRequired().HasMaxLength(50);
            entity.Property(a => a.TotalBids).IsRequired();
            entity.Property(a => a.WinnerId);
            entity.Property(a => a.IsActive).IsRequired();

            // Configuración de la relación Auction y Product
            entity.HasOne(a => a.Product)
                .WithOne(p => p.Auction)
                .HasForeignKey<Auction>(a => a.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            //Configuración de la relación de Auction con User (Seller)
            entity.HasOne(a => a.Seller)
                .WithMany(u => u.Auctions)
                .HasForeignKey(a => a.SellerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de la entidad Bid
        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.AuctionId).IsRequired();
            entity.Property(b => b.UserId).IsRequired();
            entity.Property(b => b.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(b => b.BidTime).IsRequired();

            //Configuración de la relación de Bid con Auction
            entity.HasOne(b => b.Auction)
                .WithMany(a => a.Bids)
                .HasForeignKey(b => b.AuctionId)
                .OnDelete(DeleteBehavior.Cascade);

            //Configuración de la relación de Bid con User
            entity.HasOne(b => b.User)
                .WithMany(u => u.Bids)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}

