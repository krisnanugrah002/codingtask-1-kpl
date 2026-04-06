# Advanced Constructor Injection Assignment

## Case Study: Constructor Injection – Monthly Transaction Report

### Learning Objectives:

* Master constructor injection with multiple dependencies
* Apply interface segregation and separation of concerns
* Improve testability through dependency mocking

### Case Description:

An internal financial application has a class called `ReportService` that is responsible for generating monthly transaction reports and sending them to managers via email. Currently, `ReportService` directly creates instances of `TransactionFetcher`, `ReportFormatter`, and `EmailMessageService`.

This practice makes the class difficult to test, inflexible, and in violation of the Single Responsibility Principle and the Dependency Inversion Principle.

---

### Initial Code

#### `TransactionFetcher.cs`

```csharp
public class TransactionFetcher
{
    public string GetData()
    {
        return "Transaction data";
    }
}
```

#### `ReportFormatter.cs`

```csharp
public class ReportFormatter
{
    public string Format(string data)
    {
        return "Formatted Report: " + data;
    }
}
```

#### `EmailMessageService.cs`

```csharp
using System;

public class EmailMessageService
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}
```

#### `ReportService.cs`

```csharp
public class ReportService
{
    private TransactionFetcher _fetcher = new TransactionFetcher();
    private ReportFormatter _formatter = new ReportFormatter();
    private EmailMessageService _messenger = new EmailMessageService();

    public void GenerateMonthlyReport()
    {
        var data = _fetcher.GetData();
        var report = _formatter.Format(data);
        _messenger.Send(report);
    }
}
```

#### `Program.cs`

```csharp
public class Program
{
    public static void Main()
    {
        var service = new ReportService();
        service.GenerateMonthlyReport();
    }
}
```

---

## Task

Refactor the code above using **constructor injection**, with the following steps:

1. Create three interfaces:

   * `ITransactionFetcher` with the method `string GetData();`
   * `IReportFormatter` with the method `string Format(string rawData);`
   * `IMessageService` with the method `void Send(string message);`

2. Implement each interface in the existing classes:

   * `TransactionFetcher` → `ITransactionFetcher`
   * `ReportFormatter` → `IReportFormatter`
   * `EmailMessageService` → `IMessageService`

3. Refactor `ReportService` so that all dependencies are provided through the constructor.

4. Create `Program.cs` as the composition root that injects all dependencies into `ReportService`.

---