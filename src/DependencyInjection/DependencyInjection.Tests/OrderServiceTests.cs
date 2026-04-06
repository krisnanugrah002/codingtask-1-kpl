using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Tests;

using DependencyInjection.SimpleConstructorDI;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

[TestClass]
public class OrderServiceTests
{
    [TestMethod]
    public void PlaceOrder_ShouldCallSend_WithCorrectMessage()
    {
        // Arrange
        var mockService = new Mock<IMessageService>();
        var orderService = new OrderService(mockService.Object);

        // Act
        orderService.PlaceOrder();

        // Assert
        mockService.Verify(
            s => s.Send("Order placed successfully."),
            Times.Once,
            "Expected Send to be called once with the correct message."
        );
    }
}

