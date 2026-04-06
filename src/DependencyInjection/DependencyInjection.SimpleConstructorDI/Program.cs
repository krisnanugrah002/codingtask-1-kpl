using System;

namespace DependencyInjection.SimpleConstructorDI;

public class Program
{
    public static void Main(string[] args)
    {
        var orderService = new OrderService();
        orderService.PlaceOrder();

        // Isikan kode yang menggunakan constructor injection
   }
}
