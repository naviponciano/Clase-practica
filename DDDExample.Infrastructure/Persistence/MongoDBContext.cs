using System;
using MongoDB.Driver;
using DDDExample.Domain.Entities;

namespace DDDExample.Infrastructure.Persistence
{
    public class MongoDBContext<T> where T : Entity
    {
        private readonly IMongoCollection<T> _collection;

        public MongoDBContext(IMongoDatabase database, string collectionName)
        {
            // Validar parámetros
            if (database == null)
                throw new ArgumentNullException(nameof(database));

            if (string.IsNullOrWhiteSpace(collectionName))
                throw new ArgumentException("El nombre de la colección no puede estar vacío", nameof(collectionName));

            _collection = database.GetCollection<T>(collectionName);
        }

        // Obtener colección 
                public IMongoCollection<T> Collection => _collection;

        
    }
}