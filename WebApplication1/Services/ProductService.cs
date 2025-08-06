using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.IO;
using System.Reflection.Emit;
using System.Xml.Linq;
using ProductsAPI.DTOs;
using ProductsAPI.Interfaces;
using ProductsAPI.Model;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProductsAPI.Services
{

    /// <summary>
    /// [ Service ]     ← Business logic, core of the app
    /// The Service Layer:
    //Contains business logic
    //Applies rules like calculations, conditions, or decision-making logic.
    //Acts as a middle layer
    //Sits between the Controller (API) and the Model/Data access layer.
    //Keeps controllers thin
    //Controllers just call service methods, not the business logic directly.
    //Encourages reusability
    //Services can be used in other places (e.g., background jobs, unit tests).
    //Improves testability
    //Services are easier to mock/test than controllers.
    /// </summary>
    public class ProductService: IProductService
    {
        private readonly List<Product> _products = new();
        private int _nextId = 1;

      // public IEnumerable<Product> GetAll() => _products;

        public IEnumerable<Product> GetAll()
        {
            Product? product1 = new Product();
            product1.Id = 1;
            product1.Name = "Product 1";
            product1.Price = 10.99m;
            _products.Add(product1);
            return _products.OrderBy(p => p.Name);
        }

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public Product Create(ProductDTO dto)
        {
            var product = new Product
            {
                Id = _nextId++,
                Name = dto.Name,
                Price = dto.Price
            };

            _products.Add(product);
            return product;
        }

        public bool Delete(int id)
        {
            var product = GetById(id);
            if (product == null) return false;

            _products.Remove(product);
            return true;
        }
    }
}
