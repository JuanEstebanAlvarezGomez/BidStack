using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Repositories;
using BidStack.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace BidStack.Domain.Services
{
    public class ProductService : IProductService
    {
      private readonly IProductRepository _productRepository;
      private readonly ILogger <ProductService> _logger; 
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
        public async Task<IEnumerable<Product>> GetAllAsync()

        {

            _logger.LogInformation("Retrieving all Products");

            return await _productRepository.GetAllAsync();

        }


        public async Task<Product?> GetByIdAsync(int id)

        {

            _logger.LogInformation("Retrieving Product with ID: {ProductId}", id);

            var Product = await _productRepository.GetByProductIdAsync(id);


            if (Product == null)

                _logger.LogWarning("Product with ID {ProductId} not found", id);


            return Product;

            public async Task<IEnumerable<Product>> GetByUserAsync(int UserId)

        {

            // Validar que el equipo existe

            var UserExists = await _userRepository.ExistsAsync(UserId);

            if (!UserExists)

            {

                _logger.LogWarning("User with ID {UserId} not found", UserId);

                throw new KeyNotFoundException(

                $"No se encontró el equipo con ID {UserId}");

            }


            _logger.LogInformation("Retrieving Products for User ID: {UserId}", UserId);

            return await _productRepository.GetByUserAsync(UserId);

        }


        public async Task<Product> CreateAsync(Product Product)

        {

            // Validar que el equipo existe

            var UserExists = await _userRepository.ExistsAsync(Product.SellerId);

            if (!UserExists)

            {

                _logger.LogWarning("User with ID {UserId} not found", Product.SellerId);

                throw new KeyNotFoundException(

                $"No se encontró el equipo con ID {Product.SellerId}");

            }


            // Validar número de camiseta único en el equipo

            var existingProduct = await _productRepository

            .GetByUserAndNumberAsync(Product.SellerId, Product.Number);

            if (existingProduct != null)

            {

                _logger.LogWarning(

                "Number {Number} already taken in User {UserId}",

                Product.Number, Product.SellerId);

                throw new InvalidOperationException(

                $"El número {Product.Number} ya está en uso en este equipo");

            }


            _logger.LogInformation(

            "Creating Product: {FirstName} {LastName}",

            Product.FirstName, Product.LastName);

            return await _productRepository.CreateAsync(Product);

        }


        public async Task UpdateAsync(int id, Product Product)

        {

            var existingProduct = await _productRepository.GetByIdAsync(id);

            if (existingProduct == null)

            {

                throw new KeyNotFoundException(

                $"No se encontró el jugador con ID {id}");

            }


            // Validar que el nuevo equipo existe


            if (!UserExists)

            {

                throw new KeyNotFoundException(

                $"No se encontró el equipo con ID {Product.SellerId}");

            }


            // Validar número único (si cambió el número o el equipo)

            if (existingProduct.Number != Product.Number ||

            existingProduct.SellerId != Product.SellerId)

            {

                var conflict = await _productRepository

                .GetByUserAndNumberAsync(Product.SellerId, Product.Number);

                if (conflict != null && conflict.Id != id)

                {

                    throw new InvalidOperationException(

                    $"El número {Product.Number} ya está en uso en este equipo");

                }

            }


            existingProduct.FirstName = Product.FirstName;

            existingProduct.LastName = Product.LastName;

            existingProduct.BirthDate = Product.BirthDate;

            existingProduct.Number = Product.Number;

            existingProduct.Position = Product.Position;

            existingProduct.UserId = Product.UserId;


            _logger.LogInformation("Updating Product with ID: {ProductId}", id);

            await _productRepository.UpdateAsync(existingProduct);

        }


        public async Task DeleteAsync(int id)

        {

            var exists = await _productRepository.ExistsAsync(id);

            if (!exists)

            {

                throw new KeyNotFoundException(

                $"No se encontró el jugador con ID {id}");

            }


            _logger.LogInformation("Deleting Product with ID: {ProductId}", id);

            await _productRepository.DeleteAsync(id);

        }

    }

}
    
