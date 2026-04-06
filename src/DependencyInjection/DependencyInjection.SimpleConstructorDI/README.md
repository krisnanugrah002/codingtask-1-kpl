# Constructor Injection - OrderService

## Case Study: Product Ordering with Email Notification

The `OrderService` class currently creates an instance of `EmailMessageService` directly. This makes it tightly coupled and difficult to test.

### Task:

1. Create an interface `IMessageService`.
2. Create implementations `EmailMessageService` and `SmsMessageService`.
3. Refactor `OrderService` using **constructor injection**.
4. Use the `IMessageService` interface as the dependency.
5. Inject an implementation instance of `IMessageService` in the `Main` method within the `Program.cs` class.
