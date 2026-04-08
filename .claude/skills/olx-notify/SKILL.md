---
name: olx-notify
description: Надіслати Gmail draft з новими OLX оголошеннями
allowed-tools: Bash, Read
---

# OLX Notify

Створи Gmail draft з новими OLX оголошеннями.

## Кроки

1. Знайди нові оголошення (IsNew=1) з останнього scraping run:
   ```
   sqlcmd -S "(localdb)\mssqllocaldb" -d OlxDb -Q "SELECT TOP 20 l.Title, l.Price, l.Currency, l.Url, loc.City FROM Listings l JOIN Locations loc ON l.LocationId=loc.Id WHERE l.IsNew=1 AND l.Status=0 ORDER BY l.ScrapedAt DESC"
   ```
   Або з `listings_output.json` якщо БД недоступна.

2. Якщо нових оголошень немає — повідом "Нових оголошень не знайдено".

3. Якщо є нові оголошення — через Gmail MCP (`gmail_create_draft`) створи draft:
   - **Тема:** "OLX: {N} нових квартир в Івано-Франківську"
   - **Тіло:** список оголошень у форматі:
     ```
     📍 {City} | 💰 {Price} {Currency}
     {Title}
     {Url}
     ```

4. Підтверди що draft створено.
