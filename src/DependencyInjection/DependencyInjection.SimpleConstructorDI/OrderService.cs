using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.SimpleConstructorDI;

public class OrderService
{
    private EmailMessageService _messageService = new EmailMessageService();

    public void PlaceOrder()
    {
        _messageService.Send("Order placed successfully.");
    }
}