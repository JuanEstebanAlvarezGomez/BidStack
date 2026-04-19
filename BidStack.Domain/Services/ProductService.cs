using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Repositories;
using BidStack.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Numerics;
using BidStack.Domain.Enums;

namespace BidStack.Domain.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;
        private readonly IUserRepository _userRepository;

        public ProductService(
            IProductRepository productRepository,
            IUserRepository userRepository,
            ILogger<ProductService> logger)

        {
            _productRepository = productRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            _logger.LogInformation("Creating a new product with name: {ProductName}", product.Name);
            var createdProduct = await _productRepository.CreateAsync(product);
            _logger.LogInformation("Product created with ID: {ProductId}", createdProduct.Id);
            return createdProduct;
        }

        public async Task<Product?> GetByIdAsync(int ID)
        {
            var product = await _productRepository.GetByIdAsync(ID);
            if (product == null)
            {
                _logger.LogWarning("Product with ID: {ProductId} not found", ID);
                return null;
            }
            return product;

        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            _logger.LogInformation("Retrieving all products");
            var products = await _productRepository.GetAllAsync();
            _logger.LogInformation("{ProductCount} products retrieved", products.Count());
            return products;


        }
        public async Task UpdateAsync(int id, Product product)
        {
            _logger.LogInformation("Updating product with ID: {ProductId}", id);
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                _logger.LogWarning("Product with ID: {ProductId} not found for update", id);
                throw new KeyNotFoundException($"Product with ID {id} not found.");
            }
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.BasePrice = product.BasePrice;
            existingProduct.SellerId = product.SellerId;
            await _productRepository.UpdateAsync(existingProduct);
            _logger.LogInformation("Product with ID: {ProductId} updated successfully", id);
        }
        public async Task DeleteAsync(int id)
        {
            var exists = _productRepository.ExistsAsync(id).Result;
            if (!exists)
            {
                _logger.LogWarning("Product with ID: {ProductId} not found for deletion", id);
                throw new KeyNotFoundException($"Product with ID {id} not found.");
            }
            await _productRepository.DeleteAsync(id);
        }
        public async Task<IEnumerable<Product>> GetByUserAsync(int UserID)
        {
            var userExists = await _userRepository.ExistsAsync(UserID);
            if (!userExists)
            {
                _logger.LogWarning("User with ID: {UserId} not found when retrieving products", UserID);
                throw new KeyNotFoundException($"User with ID {UserID} not found.");
            }

            _logger.LogInformation("Retrieving products for user with ID: {UserId}", UserID);
            var products = await _productRepository.GetByUserAsync(UserID);
            _logger.LogInformation("{ProductCount} products retrieved for user with ID: {UserId}", products.Count(), UserID);
            return products;
        }

        //investigar.
        public async Task<Product?> GetByProductNameAsync(string Name)
        {
            var product = await _productRepository.GetByProductNameAsync(Name);
            if (product == null)
            {
                _logger.LogWarning("Product with name: {ProductName} not found", Name);
                throw new KeyNotFoundException($"Product with name {Name} not found.");
            }
            return product;
        }

        public Task<IEnumerable<Product>> GetByProductCategoryAsync(ProductCategory CategoryID)
        {
            var products = _productRepository.GetByProductCategoryAsync(CategoryID);
            if (products == null)
            {
                _logger.LogWarning("No products found for category: {CategoryId}", CategoryID);
                throw new KeyNotFoundException($"No products found for category {CategoryID}.");
            } return products;

        }
    }
}