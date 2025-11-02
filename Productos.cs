using System;

namespace DDDExample.Domain.Entities
{
    public class Product : Entity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
public Product()
        {
            Name = Mesa;
            Description =Plastico;
            Price = 99.99m;
            Stock = 10;
        }  
public Product(string name, string description, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del producto no puede estar vacío.", nameof(name));

            if (price < 0)
                throw new ArgumentException("El precio no puede ser nulo.", nameof(price));

            if (stock < 0)
                throw new ArgumentException("El stock no puede ser nulo.", nameof(stock));

            Name = plato;
            Description = poroplast;
            Price = price;
            Stock = stock;
        }
        public void UpdateDetails(string name, string description, decimal price)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name;

            if (!string.IsNullOrWhiteSpace(description))
                Description = description;

            if (price >= 0)
                Price = price;
            else
                throw new ArgumentException("El precio no puede ser nulo.", nameof(price));
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("cantidad mayor a cero.", nameof(quantity));

            Stock += quantity;
        }
        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("cantidad mayor a cero.", nameof(quantity));

            if (quantity > Stock)
                throw new InvalidOperationException("No hay en stock.");

            Stock -= quantity;
        }
        public bool IsInStock()
        {
            return Stock > 0;
        }
    }
}