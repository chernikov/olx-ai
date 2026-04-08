---
name: test-gen
description: Згенерувати xUnit unit тести з Moq для OLX класу
argument-hint: <ClassName> [ProjectName]
allowed-tools: Read, Glob, Grep, Write
---

# Test Gen

Згенеруй unit тести для OLX класу.

## Аргументи

Користувач вказав: $ARGUMENTS
- **ClassName**: назва класу (напр. OlxScraperService, ListingRepository)
- **ProjectName**: OLX.Parser | OLX.Data | OLX.McpServer (необов'язково)

## Кроки

1. Знайди клас в codebase (Glob/Grep по ClassName)

2. Прочитай файл класу — визнач:
   - Публічні методи і їх сигнатури
   - Залежності (constructor parameters)
   - Бізнес-логіку яку треба перевірити

3. Переконайся що є тестовий проект або створи його структуру в `tests/OLX.Tests/`

4. Створи файл тестів `tests/OLX.Tests/<ClassName>Tests.cs`:
   - xUnit (`[Fact]`, `[Theory]`)
   - Moq для залежностей
   - Покриття: happy path, edge cases, exceptions
   - Описові назви: `MethodName_Condition_ExpectedResult`

5. Виведи список створених тестів.

## Паттерни

```csharp
// Arrange
var mockRepo = new Mock<IListingRepository>();
mockRepo.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(listing);
var sut = new MyService(mockRepo.Object);

// Act
var result = await sut.DoSomethingAsync(1);

// Assert
Assert.NotNull(result);
mockRepo.Verify(r => r.GetByIdAsync(1, default), Times.Once);
```
