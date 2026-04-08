---
name: ca-scaffold
description: Згенерувати шаблон Clean Architecture шару для OLX проекту
argument-hint: <layer> [feature-name]
allowed-tools: Bash, Write, Read
---

# CA Scaffold

Згенеруй шаблон Clean Architecture шару.

## Аргументи

Користувач вказав: $ARGUMENTS
- **layer**: Core | Data | Parser | Web | McpServer
- **feature-name**: назва фічі (необов'язково, напр. "Listing", "Report")

## Структура шарів

### Core
Entities, Interfaces, DTOs, Settings, Enums
Namespace: `OLX.Core.<SubFolder>`

### Data  
Repositories (з базовим CRUD), Configurations (Fluent API)
Namespace: `OLX.Data.Repositories`

### Parser
Services (з InjectionService), BackgroundServices
Namespace: `OLX.Parser.Services`

### Web
Controllers (з Index/Details), ViewModels, Views (Razor)
Namespace: `OLX.Web.Controllers`

### McpServer
Services, Tools (з MCP Tool attributes)
Namespace: `OLX.McpServer.Tools`

## Кроки

1. Визнач який шар і яка фіча потрібна
2. Створи файли з правильними namespace і базовими реалізаціями
3. Дотримуйся існуючих паттернів з інших файлів проекту
4. Повідом які файли створено
