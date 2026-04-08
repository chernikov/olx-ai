---
name: db-query
description: Виконати довільний SQL запит до OlxDb
argument-hint: "<SQL query>"
allowed-tools: Bash
---

# DB Query

Виконай SQL запит до OLX бази даних.

## Аргументи

SQL запит: $ARGUMENTS

## Кроки

1. Виконай запит:
   ```
   sqlcmd -S "(localdb)\mssqllocaldb" -d OlxDb -Q "$ARGUMENTS"
   ```

2. Виведи результат у зрозумілому форматі.

3. Якщо запит повернув помилку — поясни причину і запропонуй виправлення.

## Приклади запитів

```sql
-- Кількість оголошень по статусах
SELECT Status, COUNT(*) FROM Listings GROUP BY Status

-- Останні 5 оголошень
SELECT TOP 5 Title, Price, ScrapedAt FROM Listings ORDER BY ScrapedAt DESC

-- Всі таблиці в БД
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'
```
