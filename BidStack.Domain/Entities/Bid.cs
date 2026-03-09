using System;
using System.Collections.Generic;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class Bid : AuditBase
    {
        public int AuctionId { get; set; }

        public Auction? Auction { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public decimal Amount { get; set; }

        public DateTime BidTime { get; set; } = DateTime.UtcNow;

        public int PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;
    }
}
