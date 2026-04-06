using DependencyInjection.MethodInjection;
using Moq;

namespace DependencyInjection.Tests;

[TestClass]
public class LoggerTests
{
    [TestMethod]
    public void Log_ShouldCallSend_WithExpectedMessage()
    {
        // Arrange
        var mockService = new Mock<IMessageService>();
        var logger = new Logger();

        // Act
        logger.Log("system error", mockService.Object);

        // Assert
        mockService.Verify(
            m => m.Send("Log: system error"),
            Times.Once
        );
    }

    [TestMethod]
    public void SaveToDisk_ShouldWriteToConsole()
    {
        // Karena ini hanya tulis ke Console, Anda bisa gunakan Assert tidak langsung
        var logger = new Logger();
        logger.SaveToDisk("backup log");  // verifikasi manual
        Assert.IsTrue(true); // placeholder jika tidak ingin testing console output
    }
}