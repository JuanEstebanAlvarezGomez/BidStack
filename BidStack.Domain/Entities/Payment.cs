using BidStack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class Payment : AuditBase
    {
        public decimal Amount { get; set; }

        public PayStatus Status { get; set; } = PayStatus.Pending;

        public DateTime? PaymentDate { get; set; }

        public string? TransactionId { get; set; }

        //Relación con Auction
        public int AuctionId { get; set; }

        public Auction? Auction { get; set; }

        //Relación con usuario
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        //Relación con Bid
        public int BidId { get; set; }

        public Bid Bid { get; set; } = null!;
    }
}
