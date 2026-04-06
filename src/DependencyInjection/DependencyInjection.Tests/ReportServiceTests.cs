using DependencyInjection.AdvancedConstructorDI;
using Moq;

namespace DependencyInjection.Tests;

[TestClass]
public class ReportServiceTests
{
    [TestMethod]
    public void GenerateMonthlyReport_ShouldCallAllDependencies_WithCorrectFlow()
    {
        // Arrange
        var mockFetcher = new Mock<ITransactionFetcher>();
        var mockFormatter = new Mock<IReportFormatter>();
        var mockMessenger = new Mock<IMessageService>();

        mockFetcher.Setup(f => f.GetData()).Returns("raw data");
        mockFormatter.Setup(f => f.Format("raw data")).Returns("formatted report");

        var service = new ReportService(mockFetcher.Object, mockFormatter.Object, mockMessenger.Object);

        // Act
        service.GenerateMonthlyReport();

        // Assert
        mockFetcher.Verify(f => f.GetData(), Times.Once, "Expected GetData to be called once.");
        mockFormatter.Verify(f => f.Format("raw data"), Times.Once, "Expected Format to be called with 'raw data'.");
        mockMessenger.Verify(m => m.Send("formatted report"), Times.Once, "Expected Send to be called with 'formatted report'.");
    }
}

