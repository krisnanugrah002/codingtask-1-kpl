# Property Injection - CheckoutService

## Case Study: Optional Checkout Notification

There is a class named `CheckoutService` that is responsible for processing checkout and sending notifications to users.
However, the class currently uses and creates an instance of `EmailMessageService` directly, which makes it difficult to test and inflexible if you want to switch the notification method, for example to SMS or WhatsApp.

The notification during checkout is optional. If there is no instance of the message service (`messageService is null`), then no notification is sent.

Refactor the code using the **property injection** technique so that `CheckoutService` no longer has a direct dependency on `EmailMessageService` and remains flexible when using different notification methods.

### Refactoring Task:

1. Create an interface `IMessageService`.
2. Create implementations `EmailMessageService` and `SmsMessageService`.
3. Add the property `public IMessageService MessageService { get; set; }`.
4. Move object instantiation to `Program.cs`.
