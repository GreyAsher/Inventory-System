using AppService.Interfaces;
using Domain.Entities;
using Moq;
using PorcelainInventoryApp.ViewModels;


namespace AppTest
{
    public class ProductViewModelTests
    {
        private readonly Mock<IProductService> _mockProductService;

        public ProductViewModelTests()
        {
            _mockProductService = new Mock<IProductService>();
        }

        [Fact]
        public async Task LoadProducts_PopulatesProductsCollection()
        {
            // Arrange
            var products = new List<Product>
        {
            new Product { ProductID = 1, ProductName = "Test Product", Category = new Category { CategoryName = "Cat1" } }
        };
            _mockProductService.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(products);

            var viewModel = new ProductViewModel(_mockProductService.Object);

            // Act
            await Task.Delay(100); // Wait for async constructor call to finish

            // Assert
            Assert.Single(viewModel.Products);
            Assert.Equal("Test Product", viewModel.Products[0].ProductName);
        }
    }

}
