
using DependencyInjection.PropertyInjection;
using Moq;

namespace DependencyInjection.Tests;

[TestClass]
public class CheckoutServiceTests
{
    [TestMethod]
    public void CompleteCheckout_ShouldSendMessage_IfMessageServiceIsNotNull()
    {
        // Arrange
        var mockService = new Mock<IMessageService>();
        var checkout = new CheckoutService { MessageService = mockService.Object };

        // Act
        checkout.CompleteCheckout();

        // Assert
        mockService.Verify(
            m => m.Send("Checkout complete."),
            Times.Once,
            "Expected Send to be called once if MessageService is provided."
        );
    }

    [TestMethod]
    public void CompleteCheckout_ShouldDoNothing_IfMessageServiceIsNull()
    {
        // Arrange
        var checkout = new CheckoutService(); // MessageService is null

        // Act + Assert
        // No exception should be thrown
        checkout.CompleteCheckout();

        // Test passes if no exception is thrown
        Assert.IsTrue(true);
    }
}

