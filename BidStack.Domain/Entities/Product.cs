using BidStack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class Product : AuditBase
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public ProductCategory Category { get; set; }

        public string? ImageUrl { get; set; }

        // Relación con usuario vendedor
        public int SellerId { get; set; }
        public User Seller { get; set; } = null!;


        // Relación con subasta
        public Auction? Auction { get; set; }

        //
    }
}

