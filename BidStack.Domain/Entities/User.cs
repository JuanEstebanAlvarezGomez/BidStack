using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class User : AuditBase
    {
        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; } 

        public bool IsActive { get; set; } = true;

        // Relaciones
        public ICollection<Product>? Products { get; set; }

        public ICollection<Auction>? Auctions { get; set; }

        public ICollection<Bid>? Bids { get; set; }

        public ICollection<Payment>? Payments { get; set; }
    }
}
