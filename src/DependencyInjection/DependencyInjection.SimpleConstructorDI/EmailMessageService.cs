using System;

namespace DependencyInjection.SimpleConstructorDI;

public class EmailMessageService
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}