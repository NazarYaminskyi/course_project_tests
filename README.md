# Каталог манґи та манґак

Курсовий проєкт з розробки й тестування каталогу манґи та манґак.

- **MangaCatalog.Web** — ASP.NET Core MVC на .NET 10.
- **MangaCatalog.UnitTests** — модульні тести xUnit.
- **MangaCatalog.UITests** — браузерні тести Selenium WebDriver і xUnit.

## Запуск

Потрібні .NET 10 SDK, PostgreSQL і Google Chrome для браузерних тестів. На новому ПК перед запуском налаштуйте базу за інструкцією нижче.
Виконайте з кореня репозиторію:

```powershell
dotnet restore
dotnet run --project MangaCatalog.Web --launch-profile http
```

Відкрийте [локальний каталог](http://localhost:5239). Для зупинки натисніть Ctrl+C.

## Робота з каталогом

1. На вкладці «Манґаки» додайте манґаку. Між роками народження і дебюту має бути принаймні 10 років.
2. На вкладці «Манґа» додайте твір, виберіть манґаку та заповніть усі поля.
3. Скористайтеся пошуком, фільтрами та сортуванням. Відкрийте картку для перегляду, редагування або видалення.
4. Перед видаленням манґаки передайте його твори іншому манґаці або видаліть їх.

Це локальний навчальний каталог без автентифікації. Кожен, хто має доступ до застосунку, може змінювати записи.

## Тестування

Кожен сценарій Selenium використовує окрему базу SQLite у пам’яті. Для збереження знімків задайте змінну середовища CATALOG_SCREENSHOTS зі шляхом до папки.

```powershell
dotnet test
```

Для окремого запуску використовуйте `dotnet test MangaCatalog.UnitTests` або `dotnet test MangaCatalog.UITests`.
Браузерний тест самостійно запускає локальний сервер на вільному порту та Chrome у фоновому режимі.
Під час першого запуску Selenium Manager може знадобитися інтернет для завантаження ChromeDriver.

## PostgreSQL

Для локальної розробки використовується PostgreSQL на localhost:5432. База `manga_catalog_course` належить окремій ролі `manga_catalog_app`. У режимі Development рядок підключення зберігається в .NET User Secrets за ключем `ConnectionStrings:Catalog`. Пароль у Git не додавайте.

На іншому ПК створіть базу та її власника, задайте рядок підключення через User Secrets або змінну середовища `ConnectionStrings__Catalog` і застосуйте міграції з кореня репозиторію.

```powershell
dotnet tool restore
dotnet ef database update --project MangaCatalog.Web -- --environment Development
```
