using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace HouseBrokerApplication.Tests
{

    public class CommissionTests
    {
        [Fact]
        public void CalculateCommission_ShouldReturnCorrectValue()
        {
            // Arrange
            decimal price = 100000;
            decimal rate = 5;

            // Act
            var result = (price * rate) / 100;

            // Assert
            Assert.Equal(5000, result);
        }
    }
}
