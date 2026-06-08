using Xunit;
using RevenueBilling.Core;

namespace RevenueBilling.Tests
{
    public class BillingServiceTests
    {
        [Fact]
        public void GetBillingStatus_PaymentRejected_ReturnsSuspend()
        {
            // Arrange
            var service = new BillingService();

            // Act
            string result = service.GetBillingStatus("Normal", "Rejected", false);

            // Assert
            Assert.Equal("Suspend - Transfer to Direct Payment", result);
        }

        [Fact]
        public void GetBillingStatus_PendingAndCovered_ReturnsAllowCovered()
        {
            // Arrange
            var service = new BillingService();

            // Act
            string result = service.GetBillingStatus("Normal", "Pending", true);

            // Assert
            Assert.Equal("Allow - Covered by Insurance", result);
        }

        [Fact]
        public void GetBillingStatus_PendingNotCovered_ReturnsBlock()
        {
            // Arrange
            var service = new BillingService();

            // Act
            string result = service.GetBillingStatus("Normal", "Pending", false);

            // Assert
            Assert.Equal("Block - Awaiting Payment", result);
        }

        [Fact]
        public void GetBillingStatus_PaidAndVip_ReturnsAllowVip()
        {
            // Arrange
            var service = new BillingService();

            // Act
            string result = service.GetBillingStatus("VIP", "Paid", false);

            // Assert
            Assert.Equal("Allow - VIP Priority", result);
        }

        [Fact]
        public void GetBillingStatus_PaidNotVip_ReturnsStandardPaid()
        {
            // Arrange
            var service = new BillingService();

            // Act
            string result = service.GetBillingStatus("Normal", "Paid", false);

            // Assert
            Assert.Equal("Allow - Standard Paid", result);
        }
    }
}