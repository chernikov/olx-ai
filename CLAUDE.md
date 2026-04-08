# OLX Scraper — Project Guide for Claude

## Що це за проект

OLX скрапер квартир в Івано-Франківську. Збирає оголошення з [OLX](https://www.olx.ua/uk/nedvizhimost/kvartiry/ivano-frankovsk/?currency=UAH), категоризує по тегах (тип: продаж/оренда, ціна), зберігає в MS SQL і Google Sheets, показує у веб-інтерфейсі.

---

## Архітектура

```
OLX.Core          — entities, interfaces, DTOs, settings (без залежностей)
OLX.Data          — EF Core + MS SQL, репозиторії, UnitOfWork
OLX.Parser        — HtmlAgilityPack + Playwright scraper, BackgroundService
OLX.Web           — ASP.NET Core MVC, звіти, дашборд
OLX.McpServer     — .NET MCP сервер (Google Sheets інтеграція)
```

**Залежності:** Core ← Data, Core ← Parser, Core+Data+Parser ← Web, Core ← McpServer

**Clean Architecture правило:** OLX.Data і OLX.Parser не знають один про одного. Тільки OLX.Web є composition root.

---

## MCP Сервери (підключені через .mcp.json)

| Назва | Команда | Навіщо |
|---|---|---|
| `olx` | `dotnet run --project src/OLX.McpServer` | Google Sheets: save/get listings, reports |
| `playwright` | `npx @playwright/mcp@latest` | Браузерний скрапінг OLX (JS-рендеринг) |
| `github` | `npx @modelcontextprotocol/server-github` | PR, issues |
| `memory` | `npx @modelcontextprotocol/server-memory` | Пам'ять між сесіями |
| `sqlite` | `npx mcp-server-sqlite` | Дебаг SQL запитів |
| `sequential-thinking` | `npx @modelcontextprotocol/server-sequential-thinking` | Архітектурний аналіз |
| `gmail` | claude.ai MCP | Email сповіщення |
| `google-calendar` | claude.ai MCP | Планування переглядів |
| `notion` | claude.ai MCP | Нотатки |

---

## Skills (`.claude/commands/`)

### OLX
- `/olx-scrape` — запустити парсинг OLX URL
- `/olx-report` — згенерувати звіт (ціни, теги, типи)
- `/olx-sync` — синхронізувати БД → Google Sheets
- `/olx-analyze` — тренди цін через Claude API (haiku)
- `/olx-status` — статус останніх scraping runs
- `/olx-notify` — Gmail alert при нових оголошеннях

### Розробка
- `/ca-scaffold` — згенерувати шаблон Clean Architecture шару
- `/ca-validate` — перевірити залежності між шарами
- `/db-migrate` — створити + застосувати EF Core міграцію
- `/db-seed` — засіяти тестові дані
- `/db-query` — виконати SQL запит
- `/test-gen` — згенерувати unit тести для класу
- `/test-run` — запустити тести з coverage

---

## Хуки (`.claude/settings.json`)

- **PreToolUse `Read|Bash|Grep|Glob`** → блокує доступ до `.env` файлів і API ключів
  Файл: `.claude/hooks/block-secrets.js`

---

## Конфігурація (.env)

Файл `.env` в корені проекту (НЕ комітити, в .gitignore).
Змінні:
```
ANTHROPIC_API_KEY=           # Claude API ключ
GOOGLE_SERVICE_ACCOUNT_KEY_PATH=./google-service-account.json
GOOGLE_SHEETS_ID=            # ID таблиці
OLX_START_URLS=https://www.olx.ua/uk/nedvizhimost/kvartiry/ivano-frankovsk/?currency=UAH
ConnectionStrings__OlxDatabase=Server=(localdb)\mssqllocaldb;Database=OlxDb;Trusted_Connection=True;
```

**API ключ в .NET:** читається через `Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")`, не через файл.

---

## Фаза РОЗРОБКИ — поточний стан

### Зроблено ✅
- `OLX.Core` — всі entities, interfaces, DTOs, settings, enums
- `OLX.Data` — DbContext, всі Fluent API конфігурації (5 таблиць)
- `OLX.McpServer` — проект створено, пакети додано (ModelContextProtocol, Google.Apis.Sheets.v4)
- `.claude/settings.json` — хук блокування .env
- `.claude/hooks/block-secrets.js`
- `.env` шаблон
- `.gitignore`

### В процесі 🔄
- `OLX.McpServer` — потрібно написати GoogleSheetsService + MCP Tools
- `OLX.Data` — потрібно написати репозиторії + UnitOfWork
- `OLX.Parser` — потрібно написати скрапер + BackgroundService
- `OLX.Web` — потрібно написати контролери + views
- Skills файли — ще не створені
- `.mcp.json` — ще не створений

### Наступний крок після рестарту
1. Продовжити з `OLX.McpServer/Services/GoogleSheetsService.cs`
2. Потім `OLX.McpServer/Tools/ListingTools.cs`
3. Потім `OLX.McpServer/Program.cs`
4. Потім `OLX.Data` репозиторії
5. Потім `OLX.Parser`
6. Потім `OLX.Web`
7. Потім skills у `.claude/commands/`
8. Потім `.mcp.json`

---

## Фаза ЗАПУСКУ

### Передумови
```bash
# 1. MS SQL LocalDB (є в Visual Studio) або SQL Server
# 2. .NET 8 SDK
# 3. Node.js (для Playwright MCP)
# 4. Google Service Account JSON в корені проекту
# 5. Заповнений .env файл
```

### Перший запуск
```bash
# Міграція БД
cd src/OLX.Data
dotnet ef database update --startup-project ../OLX.Web

# Запуск веб-додатку
cd src/OLX.Web
dotnet run

# Запуск MCP сервера (окремий термінал)
cd src/OLX.McpServer
dotnet run
```

### Автоматичний скрапінг
```bash
# Через Claude Code skill:
/olx-scrape

# Або через schedule (запускає Claude агента за розкладом):
/schedule
```

---

## Важливі файли

| Файл | Призначення |
|---|---|
| `src/OLX.Core/Entities/Listing.cs` | Головна entity — всі поля оголошення |
| `src/OLX.Data/Context/OlxDbContext.cs` | EF Core контекст, всі DbSets |
| `src/OLX.McpServer/Program.cs` | MCP сервер entry point |
| `src/OLX.Web/Program.cs` | Composition root — реєстрація всіх сервісів |
| `src/OLX.Parser/Services/OlxScraperService.cs` | Головний оркестратор скрапінгу |
| `.env` | Секрети (не читати через Claude — захищено хуком) |
| `.mcp.json` | Реєстрація MCP серверів |
| `.claude/settings.json` | Хуки безпеки |

---

## Команди розробки

```bash
# Білд всього рішення
dotnet build OLX.sln

# Нова міграція
dotnet ef migrations add <Name> --project src/OLX.Data --startup-project src/OLX.Web

# Тести
dotnet test OLX.sln

# Перевірка MCP сервера
dotnet run --project src/OLX.McpServer
```
