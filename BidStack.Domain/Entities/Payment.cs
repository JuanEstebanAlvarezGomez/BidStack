using BidStack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BidStack.Domain.Entities
{
    public class Payment : AuditBase
    {
        public decimal Amount { get; set; } //Monto total del pago

        public PayStatus Status { get; set; } = PayStatus.Pending; //Estado del pago: Pendiente, Completado, Fallido

        public DateTime? PaymentDate { get; set; }//fecha en la que se realizó el pago.

        public string? TransactionId { get; set; } //Identificador de la transacción de pago

        //Relación con Auction
        public int AuctionId { get; set; }//Id de la subasta asociada al pago

        public Auction? Auction { get; set; } //Subasta asociada al pago

        //Relación con usuario
        public int UserId { get; set; }//Id del usuario que realizó el pago

        public User User { get; set; } = null!; //Usuario que realizó el pago

        //Relación con Bid
        public int BidId { get; set; }//Id de la oferta asociada al pago

        public Bid Bid { get; set; } = null!;//Oferta asociada al pago
    }
}
