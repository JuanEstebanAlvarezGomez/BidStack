using BidStack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using BidStack.Domain.Enums;    
using BidStack.Domain.Interfaces.Repositories;


namespace BidStack.Domain.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> GetByUserAsync(int UserId);

        Task<Product?> GetByProductNameAsync(string Name);

        Task<Product> GetByIdAsync(int ID);

        Task<Product> CreateAsync(Product product);

        Task UpdateAsync(int id, Product product);

        Task<IEnumerable<Product>> GetByProductCategoryAsync(ProductCategory CategoryID);

        Task DeleteAsync(int id);
    }
}
