using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using DDDExample.Domain.Entities;
using DDDExample.Domain.Repositories;

namespace DDDExample.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _collection;

        public ProductRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Product>("Products");
            CreateIndexes();
        }

        private void CreateIndexes()
        {
            var indexKeys = Builders<Product>.IndexKeys.Ascending(p => p.Name);
            var indexOptions = new CreateIndexOptions { Unique = false };
            _collection.Indexes.CreateOne(new CreateIndexModel<Product>(indexKeys, indexOptions));
        }

        // Obtener todos los productos
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        // Obtener por Id
        public async Task<Product> GetByIdAsync(Guid id)
        {
            return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        // Agregar producto
        public async Task AddAsync(Product product)
        {
            await _collection.InsertOneAsync(product);
        }

        // Actualizar producto
        public async Task UpdateAsync(Product product)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
            await _collection.ReplaceOneAsync(filter, product);
        }

        // Eliminar producto
        public async Task DeleteAsync(Guid id)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
            await _collection.DeleteOneAsync(filter);
        }

        // Productos dentro de un rango de precios
        public async Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            var filter = Builders<Product>.Filter.Gte(p => p.Price, minPrice) &
                         Builders<Product>.Filter.Lte(p => p.Price, maxPrice);
            return await _collection.Find(filter).ToListAsync();
        }

        // Productos con stock disponible
        public async Task<IEnumerable<Product>> GetProductsInStockAsync()
        {
            var filter = Builders<Product>.Filter.Gt(p => p.Stock, 0);
            return await _collection.Find(filter).ToListAsync();
        }
    }
}