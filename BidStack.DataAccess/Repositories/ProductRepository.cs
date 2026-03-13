using BidStack.DataAccess.Context;
using BidStack.Domain.Entities;
using BidStack.Domain.Enums;
using BidStack.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BidStack.DataAccess.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(BidDbContext context) : base(context)

        {
        }

        public async Task<IEnumerable<Product>> GetByUserAsync(int UserId)

        {

            return await _dbSet

            .Where(p => p.Id == UserId)

            .Include(p => p.SellerId)

            .ToListAsync();

        }


        public async Task<Product?> GetByProductNameAsync(string Name)

        {

            return await _dbSet

            .FirstOrDefaultAsync(p => p.Name == Name);

        }


        public async Task<IEnumerable<Product>> GetAllAsync(int UserID)

        {

            return await _dbSet

            .Include(p => p.SellerId)

            .ToListAsync();

        }


        public async Task<Product?> GetByProductIdAsync(int ID)

        {

            return await _dbSet

            // .Include(p => p.Id)

            .FirstOrDefaultAsync(p => p.Id == ID);

        }


        public async Task<IEnumerable<Product>> GetByProductCategoryAsync(ProductCategory CategoryID)
        {
            return await _dbSet
            .Where(p => p.Category == CategoryID)
            .ToListAsync();
        }
    }
}