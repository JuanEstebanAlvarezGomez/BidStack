using System;
using System.Collections.Generic;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class Bid : AuditBase
    {
        public int AuctionId { get; set; } // Id de la subasta a la que pertenece la oferta 

        public Auction? Auction { get; set; }// Subasta a la que pertenece la oferta

        public int UserId { get; set; }// Id del usuario que realizó la oferta

        public User? User { get; set; }// Usuario que realizó la oferta

        public decimal Amount { get; set; }// Monto de la oferta

        public DateTime BidTime { get; set; } = DateTime.UtcNow; // Fecha y hora en que se realizó la oferta

        public int PaymentId { get; set; } // Id del pago asociado a la oferta (si la oferta es ganadora)
        public Payment Payment { get; set; } = null!; // Pago asociado a la oferta (si la oferta es ganadora)
    }
}
