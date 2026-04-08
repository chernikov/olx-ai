---
name: olx-status
description: Показати статус останніх scraping runs з бази даних OlxDb
allowed-tools: Bash
---

# OLX Status

Перевір статус останніх OLX scraping runs.

## Кроки

1. Виконай SQL запит до LocalDB:
   ```
   sqlcmd -S "(localdb)\mssqllocaldb" -d OlxDb -Q "SELECT TOP 10 Id, FORMAT(StartedAt, 'yyyy-MM-dd HH:mm') AS StartedAt, Status, ListingsFound, ListingsNew, ListingsUpdated, ErrorMessage FROM ScrapingRuns ORDER BY StartedAt DESC"
   ```

2. Виведи результати у зрозумілому форматі:
   - Статус кожного run (Running / Completed / Failed / Cancelled)
   - Скільки оголошень знайдено / нових / оновлених
   - Помилки якщо є

3. Якщо БД недоступна або таблиця не існує — повідом що потрібно виконати `/db-migrate`.
