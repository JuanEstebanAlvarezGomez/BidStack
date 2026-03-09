using System;
using System.Collections.Generic;
using System.Text;
using BidStack.Domain.Enums;

namespace BidStack.Domain.Entities
{
    public class Auction : AuditBase
    {
        // Producto que se subasta
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        // Usuario vendedor
        public int SellerId { get; set; }
        public User Seller { get; set; } = null!;

        // Precio inicial
        public decimal StartingPrice { get; set; }

        // Precio actual
        public decimal CurrentPrice { get; set; }

        // Incremento mínimo entre ofertas
        public decimal MinimumBidIncrement { get; set; }

        // Fecha de inicio
        public DateTime StartTime { get; set; }

        // Fecha de finalización
        public DateTime EndTime { get; set; }

        // Estado de la subasta
        public AuctionStatus Status { get; set; } = AuctionStatus.Active;

        // Cantidad total de ofertas
        public int TotalBids { get; set; }

        // Usuario ganador (REVISAR que si la subasta no ha finalizado, este campo debe ser null o 0)
        public int WinnerId { get; set; }

        // Indica si la subasta sigue activa
        public bool IsActive { get; set; } = true;

        //---Relación con Payment---
        public int PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;

        //Relación con bid
        public ICollection<Bid>? Bids { get; set; } = new List<Bid>();
    }
}
