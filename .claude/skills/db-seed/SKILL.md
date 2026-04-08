---
name: db-seed
description: Засіяти тестові дані в OlxDb для розробки
allowed-tools: Bash
---

# DB Seed

Засій тестові дані в OLX базу даних.

## Кроки

Виконай SQL команди через sqlcmd до `(localdb)\mssqllocaldb` база `OlxDb`:

1. **Категорії** (якщо не існують):
   ```sql
   IF NOT EXISTS (SELECT 1 FROM Categories WHERE Slug='sale')
   INSERT INTO Categories (Name, Slug, ParentCategoryId) VALUES
     (N'Квартири — продаж', 'sale', NULL),
     (N'Квартири — оренда', 'rent', NULL),
     (N'Кімнати', 'rooms', NULL)
   ```

2. **Локації** (якщо не існують):
   ```sql
   IF NOT EXISTS (SELECT 1 FROM Locations WHERE City=N'Івано-Франківськ')
   INSERT INTO Locations (City, Region) VALUES
     (N'Івано-Франківськ', N'Івано-Франківська область'),
     (N'Надвірна', N'Івано-Франківська область')
   ```

3. **ScrapingRun** (тестовий):
   ```sql
   INSERT INTO ScrapingRuns (StartedAt, Status, ListingsFound, ListingsNew, ListingsUpdated, ErrorCount)
   VALUES (GETUTCDATE(), 2, 10, 10, 0, 0)
   ```

4. **Оголошення** (10 шт):
   Генеруй 10 записів з різними цінами (8000–150000 UAH), різними категоріями та локаціями.

5. Виведи кількість записів у кожній таблиці після seed.
