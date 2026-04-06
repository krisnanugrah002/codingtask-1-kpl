[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/aS6Fejle)
# Refactoring: Dependency Injection (Pure C#)

## Learning Objectives

This assignment trains **Dependency Injection (DI)** techniques to improve software flexibility and testability. You will refactor code that initially has direct dependencies (tight coupling) and transform it using four DI patterns:

1. Constructor Injection (simple)
2. Method Injection
3. Property Injection
4. Advanced Constructor Injection (multi-dependency)

At the end of this assignment, students are expected to understand and be able to explain these four DI patterns and be able to produce code that is flexible and easy to test.

---

## Refactoring Task: See the `README.md` in each project

---

## Case Study 1 – Constructor Injection: **OrderService**

### Description:

The `OrderService` class currently creates an instance of `EmailMessageService` directly. This makes it tightly coupled and difficult to test. Refactor it using the **Constructor Injection** technique to reduce the dependency of `OrderService` on `EmailMessageService`.

### Class Diagram:

```
+-----------------+       uses        +----------------------+
|   OrderService  |----------------->|   IMessageService     |
+-----------------+                  +----------------------+
        ^                                      ^
        |                                      |
        |                               +---------------+
        |                               | EmailMessage  |
        |                               +---------------+
        |                               | SmsMessage    |
        |                               +---------------+
```

---

## Case Study 2 – Method Injection: **Logger**

### Description:

The `Logger` class currently uses and creates an instance of `EmailMessageService` directly, but only the `Log` method requires it. This makes the class difficult to test and inflexible. Refactor it so that the `Log` method no longer has a direct dependency on `EmailMessageService` by using the **method injection** technique.

### Class Diagram:

```
+--------+
| Logger |<-------------------------+
+--------+                          |
   |                                |
   | Log(message, service)          |
   | SaveToDisk(message)            |
   |                                |
   +----------------------+         |
                          |         v
                   +-------------+-------------------+
                   |         IMessageService         |
                   +----------------------------------+
```

---

## Case Study 3 – Property Injection: **CheckoutService**

### Description:

There is a class named `CheckoutService` that is responsible for processing checkout and sending notifications to users.
However, this class currently uses and creates an instance of `EmailMessageService` directly, which makes it difficult to test and inflexible if you want to switch the notification method, for example to SMS or WhatsApp.
Delivery notification during checkout is optional. If there is no instance of the message service (`messageService is null`), then no notification is sent.
Refactor it using the **property injection** technique so that `CheckoutService` no longer has a direct dependency on `EmailMessageService` and remains flexible when using different notification methods.

### Class Diagram:

```
+------------------+
| CheckoutService  |
+------------------+
| MessageService * |----> IMessageService
+------------------+        /        \\
                          /            \\
                   EmailMessage     SmsMessage
```

---

## Case Study 4 – Advanced Constructor Injection: **ReportService**

### Description:

An internal financial application has a class called `ReportService` that is responsible for generating monthly transaction reports and sending them to managers via email. Currently, `ReportService` directly creates instances of `TransactionFetcher`, `ReportFormatter`, and `EmailMessageService`.

This practice makes the class difficult to test, inflexible, and in violation of the Single Responsibility Principle as well as the Dependency Inversion Principle.

### Class Diagram:

```
+------------------+
|  ReportService   |
+------------------+
| - fetcher        |----> ITransactionFetcher
| - formatter      |----> IReportFormatter
| - messenger      |----> IMessageService
+------------------+
```

---

## General Rules

* Use **pure C# (without a DI framework)**.
* All implementations must be placed in their respective console projects.
* All unit tests must be placed in a single test project using **MSTest** and **Moq**.