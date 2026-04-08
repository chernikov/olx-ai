---
name: olx-report
description: Звіт по OLX оголошеннях: ціни, категорії, локації за період
argument-hint: [dateFrom YYYY-MM-DD] [dateTo YYYY-MM-DD]
allowed-tools: Bash
---

# OLX Report

Згенеруй звіт по OLX оголошеннях.

## Аргументи

Користувач вказав: $ARGUMENTS

Якщо аргументи не вказані — використовуй останні 30 днів.

## Кроки

1. Виконай SQL запити до OlxDb (підставляй дати з аргументів):

   ```sql
   -- Загальна статистика
   SELECT COUNT(*) AS Total, COUNT(CASE WHEN IsNew=1 THEN 1 END) AS NewCount,
          AVG(Price) AS AvgPrice, MIN(Price) AS MinPrice, MAX(Price) AS MaxPrice
   FROM Listings WHERE Status=0 AND ScrapedAt BETWEEN '<dateFrom>' AND '<dateTo>'

   -- По категоріях
   SELECT c.Name, COUNT(*) AS Count, AVG(l.Price) AS AvgPrice
   FROM Listings l JOIN Categories c ON l.CategoryId=c.Id
   WHERE l.Status=0 GROUP BY c.Name ORDER BY Count DESC

   -- По локаціях
   SELECT loc.City, COUNT(*) AS Count
   FROM Listings l JOIN Locations loc ON l.LocationId=loc.Id
   WHERE l.Status=0 GROUP BY loc.City ORDER BY Count DESC
   ```

2. Виведи структурований звіт:
   - Загальна кількість активних / нових
   - Ціни (середня / мін / макс)
   - Топ категорії
   - Розподіл по містах
