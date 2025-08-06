
using ProductsAPI.Services;
using ProductsAPI.DTOs;
using ProductsAPI.Model;
namespace ProductsAPI.Tests
{
    public class ProductServiceTests
    {
        private ProductService _service;
        [SetUp]
        public void Setup()
        {
            _service = new ProductService();
        }

        [Test]
        //Create_Should_Add_Product_And_Assign_Id
        public void CreateProductId()
        {
            // Arrange
            var dto = new ProductDTO
            {
                Name = "Test Product",
                Price = 100.0m
            };

            // Act
            var result = _service.Create(dto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(dto.Name, result.Name);
            Assert.Greater(result.Id, 0);
        }
        [Test]
        ///GetAll_Should_Return_All_Products
        public void GetAllProducts()
        {
            // Arrange
            _service.Create(new ProductDTO { Name = "P1", Price = 10 });
            _service.Create(new ProductDTO { Name = "P2", Price = 20 });

            // Act
            var products = _service.GetAll().ToList();

            // Assert
            Assert.AreEqual(2, products.Count);
        }

        [Test]
        ///Delete_Should_Remove_Product
        public void DeleteProduct()
        {
            // Arrange
            var product = _service.Create(new ProductDTO { Name = "Delete Me", Price = 50 });

            // Act
            var success = _service.Delete(product.Id);
            var check = _service.GetById(product.Id);

            // Assert
            Assert.IsTrue(success);
            Assert.IsNull(check);
        }
    }
}
