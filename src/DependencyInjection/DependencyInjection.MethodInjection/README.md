# Method Injection - Logger

## Case Study: Dynamic Logging System

The `Logger` class currently uses and creates an instance of `EmailMessageService` directly, but only the `Log` method requires it. This makes the class difficult to test and inflexible. Refactor the code so that the `Log` method no longer has a direct dependency on `EmailMessageService` by using the method injection technique.

### Task:

1. Create an interface `IMessageService`.
2. Create implementations `EmailMessageService` and `SmsMessageService`.
3. Refactor `Logger` so that the `Log` method accepts `IMessageService` as a parameter.
4. Move object creation to `Program.cs`.
