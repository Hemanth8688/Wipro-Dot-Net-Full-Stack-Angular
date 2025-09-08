using System.Net.Http.Json;
using Xunit;
using ShopForHome.Api.DTOs;
using System.Collections.Generic;

namespace ShopForHome.Api.Tests.Integration
{
    public class ProductsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ProductsControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ShouldReturnProducts()
        {
            var response = await _client.GetAsync("/api/products");
            response.EnsureSuccessStatusCode();

            var products = await response.Content.ReadFromJsonAsync<List<ProductDtos>>();
            Assert.NotNull(products);
            Assert.True(products.Count >= 1); // At least the seeded product
        }

        [Fact]
        public async Task GetOne_ShouldReturnProduct_WhenExists()
        {
            var response = await _client.GetAsync("/api/products/41");
            response.EnsureSuccessStatusCode();

            var product = await response.Content.ReadFromJsonAsync<ProductDtos>();
            Assert.NotNull(product);
            Assert.Equal("Laptop", product.Name);
        }
    }
}
