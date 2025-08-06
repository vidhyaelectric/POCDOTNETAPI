using ProductsAPI.DTOs;
using ProductsAPI.Model;

namespace ProductsAPI.Interfaces
{

    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        Product Create(ProductDTO dto);
        bool Delete(int id);
    }
}
