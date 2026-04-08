---
name: db-migrate
description: Створити і застосувати EF Core міграцію для OLX.Data
argument-hint: <MigrationName>
allowed-tools: Bash
---

# DB Migrate

Створи і застосуй EF Core міграцію.

## Аргументи

Назва міграції: $ARGUMENTS

Якщо назва не вказана — запитай у користувача.

## Кроки

1. Створи міграцію:
   ```
   dotnet ef migrations add $ARGUMENTS --project src/OLX.Data --startup-project src/OLX.Web
   ```

2. Перевір що файл міграції створений в `src/OLX.Data/Migrations/`
   - Переглянь `Up()` і `Down()` методи
   - Переконайся що зміни виглядають правильно

3. Застосуй міграцію:
   ```
   dotnet ef database update --project src/OLX.Data --startup-project src/OLX.Web
   ```

4. Підтверди успіх:
   ```
   dotnet ef migrations list --project src/OLX.Data --startup-project src/OLX.Web
   ```

## Примітки

- Connection string з `appsettings.json` або `.env`: `(localdb)\mssqllocaldb;Database=OlxDb`
- Якщо БД не існує — EF Core створить її автоматично
