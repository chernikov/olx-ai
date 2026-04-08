---
name: olx-sync
description: Синхронізувати оголошення з бази даних у Google Sheets
allowed-tools: Bash
---

# OLX Sync

Синхронізуй оголошення з OlxDb у Google Sheets.

## Кроки

1. Перевір що MCP сервер збілджений:
   ```
   dotnet build src/OLX.McpServer
   ```

2. Запусти MCP сервер у фоні (якщо ще не запущений):
   ```
   dotnet run --project src/OLX.McpServer
   ```

3. Виклич MCP tool `save_listings_to_sheets` через MCP клієнт.

4. Виведи:
   - Кількість записів синхронізовано
   - Посилання на Google Sheets таблицю (з env GOOGLE_SHEETS_ID)
   - Час виконання

## Примітки

- Google Service Account ключ: `GOOGLE_SERVICE_ACCOUNT_KEY_PATH` з .env
- Sheets ID: `GOOGLE_SHEETS_ID` з .env
- Аркуш "Listings": Id, ExternalId, Title, Price, Currency, Category, City, Url, PublishedAt, ScrapedAt, Status, IsNew
