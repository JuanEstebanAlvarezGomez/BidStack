using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class User : AuditBase
    {
        public string Username { get; set; } = string.Empty;

        public string Fullname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; } 

        public bool IsActive { get; set; } = true; // Indica si el usuario está activo o inactivo

        // Relaciones
        public ICollection<Product>? Products { get; set; } = new List<Product>(); // Productos que el usuario ha puesto a la venta

        public ICollection<Auction>? Auctions { get; set; } = new HashSet<Auction>();  // Subastas en las que el usuario es el vendedor

        public ICollection<Bid>? Bids { get; set; } // Ofertas que el usuario ha realizado en diferentes subastas

        public ICollection<Payment>? Payments { get; set; } = new List<Payment>(); // Pagos que el usuario ha realizado por las subastas ganadas
    }
}
