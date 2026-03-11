using BidStack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BidStack.Domain.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
       

        Task<IEnumerable<Product>> GetByUserAsync(int UserID);

        Task<Product?> GetByProductNameAsync(string Name);
        Task<Product?> GetByProductIdAsync(int id);
    }
}

