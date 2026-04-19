using BidStack.Domain.Entities;
using BidStack.Domain.Enums;

namespace BidStack.API.DTOs.Request
{
    public class ProductRequestDTO
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public ProductCategory Category { get; set; }

        public string? ImageUrl { get; set; }

        public int SellerId { get; set; }

    }
}
