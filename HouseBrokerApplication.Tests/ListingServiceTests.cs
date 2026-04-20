using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HouseBrokerApplication.Tests
{
    

    public class ListingServiceTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "HouseBroker")
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddProperty_ShouldSaveProperty()
        {
            // Arrange
            var context = GetDbContext();
            var service = new PropertyService(context);

            var property = new PropertyListing
            {
                PropertyType = "Apartment",
                Location = "Kathmandu",
                Price = 500000
            };

            // Act
            var result = await service.AddProperty(property);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Kathmandu", result.Location);
            Assert.Equal(1, context.PropertyListings.Count());
        }
    }
}
