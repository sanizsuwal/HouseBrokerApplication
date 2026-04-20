using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HouseBrokerApplication.Tests
{
    

    public class PropertyControllerTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<ApplicationDbContext> _contextMock;
        private readonly Mock<IMemoryCache> _cacheMock;

        public PropertyControllerTests()
        {
            _userManagerMock = MockUserManager();
            _contextMock = new Mock<ApplicationDbContext>();
            _cacheMock = new Mock<IMemoryCache>();
        }

        [Fact]
        public async Task Create_ReturnsRedirect_WhenModelIsValid()
        {
            // Arrange
            var controller = new PropertyController(
                _userManagerMock.Object,
                _contextMock.Object,
                _cacheMock.Object
            );

            var model = new PropertyVM
            {
                PropertyType = "House",
                Location = "Lalitpur",
                Price = 1000000
            };

            controller.ModelState.Clear(); // valid model

            // Act
            var result = await controller.Create(model);

            // Assert
            Assert.IsType<RedirectResult>(result);
        }

        private static Mock<UserManager<ApplicationUser>> MockUserManager()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            return new Mock<UserManager<ApplicationUser>>(
                store.Object, null, null, null, null, null, null, null, null
            );
        }
    }
}
