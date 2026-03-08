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
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.IsActive).IsRequired();
        });

        // Configuración de la entidad Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.BasePrice).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.SellerId).IsRequired();
        });
        // Configuración de la entidad Payment
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AuctionId).IsRequired();
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PaymentDate);
            entity.Property(e => e.TransactionId).HasMaxLength(100);

        });

        // Configuración de la entidad Auction
        modelBuilder.Entity<Auction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductId).IsRequired();
            entity.Property(e => e.SellerId).IsRequired();
            entity.Property(e => e.StartingPrice).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.CurrentPrice).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.MinimumBidIncrement).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TotalBids).IsRequired();
            entity.Property(e => e.WinnerId);
            entity.Property(e => e.IsActive).IsRequired();
        });

        // Configuración de la entidad Bid
        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AuctionId).IsRequired();
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.BidTime).IsRequired();
        });
    }

}

