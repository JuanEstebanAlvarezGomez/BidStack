using BidStack.Domain.Entities;
using BidStack.Domain.Enums;

namespace BidStack.API.DTOs.Response
{
    public class ProductResponseDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public ProductCategory Category { get; set; }

        public string? ImageUrl { get; set; }

        public int SellerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
