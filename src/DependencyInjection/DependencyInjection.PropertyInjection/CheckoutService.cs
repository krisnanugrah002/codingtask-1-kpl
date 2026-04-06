namespace DependencyInjection.PropertyInjection;

public class CheckoutService
{
    public void CompleteCheckout()
    {
        var service = new EmailMessageService();
        service.Send("Checkout complete.");
    }
}