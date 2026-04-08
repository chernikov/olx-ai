---
name: ca-validate
description: Перевірити залежності між шарами Clean Architecture у OLX проекті
allowed-tools: Bash, Read, Glob
---

# CA Validate

Перевір що залежності між шарами OLX відповідають Clean Architecture правилам.

## Правила залежностей

```
OLX.Core      → без зовнішніх залежностей (тільки .NET BCL)
OLX.Data      → може залежати від: OLX.Core
OLX.Parser    → може залежати від: OLX.Core
OLX.McpServer → може залежати від: OLX.Core, OLX.Data
OLX.Web       → composition root, може залежати від всіх
```

## Кроки

1. Прочитай всі .csproj файли:
   - `src/OLX.Core/OLX.Core.csproj`
   - `src/OLX.Data/OLX.Data.csproj`
   - `src/OLX.Parser/OLX.Parser.csproj`
   - `src/OLX.McpServer/OLX.McpServer.csproj`
   - `src/OLX.Web/OLX.Web.csproj`

2. Для кожного проекту знайди `<ProjectReference>` елементи

3. Побудуй граф залежностей і виведи:
   ```
   OLX.Core    →  (нічого)
   OLX.Data    →  OLX.Core ✅
   OLX.Parser  →  OLX.Core ✅
   ...
   ```

4. Відзнач ✅ (OK) або ❌ (порушення) для кожної залежності

5. Якщо є порушення — поясни яка залежність заборонена і чому
