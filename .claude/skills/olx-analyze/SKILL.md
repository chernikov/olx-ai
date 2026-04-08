---
name: olx-analyze
description: Аналіз трендів цін на квартири в Івано-Франківську через Claude API
allowed-tools: Bash, Read
model: haiku
---

# OLX Analyze

Проаналізуй тренди цін на квартири в Івано-Франківську.

## Кроки

1. Отримай дані одним з способів:
   - Якщо є `src/OLX.Parser/listings_output.json` — прочитай його
   - Інакше — запит до OlxDb:
     ```
     sqlcmd -S "(localdb)\mssqllocaldb" -d OlxDb -Q "SELECT TOP 200 Title, Price, Currency, CategoryId, LocationId, PublishedAt, ScrapedAt, IsNew FROM Listings WHERE Status=0 ORDER BY ScrapedAt DESC"
     ```

2. Проаналізуй дані:
   - Динаміка цін (якщо є дані за кілька дат)
   - Порівняння оренда vs продаж (якщо є категорії)
   - Цінові діапазони і частота
   - Найдешевші та найдорожчі варіанти
   - Аномалії (нереально низькі або високі ціни)

3. Виведи аналіз:
   - Ключові знахідки (3-5 пунктів)
   - Рекомендації для покупця/орендаря
   - Що варто відстежувати далі
