# 🚀 Simple Backend API

✨ Простой REST API бэкенд на .NET 9 с PostgreSQL, созданный для демонстрации базовых возможностей веб-API.

## 🌟 Функциональность

- 🛠 **CRUD операции** для продуктов
- 🔄 **RESTful API** с стандартными HTTP методами
- 🐘 **PostgreSQL** база данных
- ⚡ **Entity Framework Core** ORM
- 📚 **Swagger/OpenAPI** документация
- 🔒 **HTTPS** поддержка
- 🎯 **Валидация** данных

## 🛠 Технологии

| Технология | Описание |
|------------|----------|
| [.NET 9.0](https://dotnet.microsoft.com/) | 🎯 Основная платформа |
| [Entity Framework Core 9.0](https://docs.microsoft.com/ef/core/) | 📊 ORM для работы с БД |
| [PostgreSQL](https://www.postgresql.org/) | 🐘 Реляционная база данных |
| [Swagger/OpenAPI](https://swagger.io/) | 📚 Документация API |

## 📋 Требования

- ✅ .NET 9.0 SDK
- ✅ PostgreSQL 12+
- ✅ Git
- ⚡ Рекомендуется: Visual Studio 2022 или VS Code

## ⚡ Быстрый старт

### 🎯 1. Клонирование репозитория

```bash
git clone https://github.com/your-username/simpleBackend.git
cd simpleBackend
```

### 🗄 2. Настройка базы данных

Создайте базу данных в PostgreSQL:

```sql
CREATE DATABASE productsdb;
```

Обновите connection string в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "PostgreSQLConnection": "Host=localhost;Port=5432;Database=productsdb;Username=your_username;Password=your_password;"
  }
}
```

### 🚀 3. Запуск приложения

```bash
# 📦 Восстановление пакетов
dotnet restore

# 🏗 Сборка проекта
dotnet build

# 🎬 Запуск приложения
dotnet run
```

🎉 Приложение будет доступно по адресу: `https://localhost:7000`

## 📚 API Endpoints

### 🎁 Продукты

| Метод | Endpoint | Описание | Статусы |
|-------|----------|----------|---------|
| 🔹 GET | `/api/products` | Получить все продукты | 200 ✅ |
| 🔹 GET | `/api/products/{id}` | Получить продукт по ID | 200 ✅, 404 ❌ |
| 🟢 POST | `/api/products` | Создать новый продукт | 201 ✅, 400 ❌ |
| 🟡 PUT | `/api/products/{id}` | Обновить продукт | 204 ✅, 400 ❌, 404 ❌ |
| 🔴 DELETE | `/api/products/{id}` | Удалить продукт | 204 ✅, 404 ❌ |

## 🧩 Модель данных

### 🎁 Product
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
```

## 🔧 Разработка

### 📁 Структура проекта

```
simpleBackend/
├── 🎮 Controllers/          # API контроллеры
│   └── ProductsController.cs
├── 📊 Models/               # Модели данных
│   └── Product.cs
├── ⚙️ Data/                 # Контекст базы данных
│   └── AppDbContext.cs
├── ⚡ Program.cs            # Точка входа
├── ⚙️ appsettings.json      # Конфигурация
└── 📦 simpleBackend.csproj  # Файл проекта
```

### 📦 Установка зависимостей

```bash
# 📊 Entity Framework Core
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL

# 📚 Swagger
dotnet add package Swashbuckle.AspNetCore

# 🔧 Tools
dotnet tool install --global dotnet-ef
```

### 🪼 Миграции базы данных

```bash
# ➕ Создание миграции
dotnet ef migrations add InitialCreate

# 🆙 Применение миграции
dotnet ef database update

# 🔄 Обновление базы
dotnet ef database update
```

## 📊 Документация API

🎯 После запуска приложения документация API доступна по адресу:

- 📚 **Swagger UI**: `https://localhost:7000/swagger`
- 📄 **OpenAPI спецификация**: `https://localhost:7000/swagger/v1/swagger.json`


## 🔍 Тестирование

### 📚 С использованием Swagger
1. 🎬 Запустите приложение
2. 🌐 Перейдите на `https://localhost:7000/swagger`
3. 🎮 Используйте интерактивный UI для тестирования API

### 🛠 С использованием curl или Postman
🔄 Используйте примеры запросов выше для тестирования endpoints.

## 🚨 Решение проблем

### ❌ Ошибка подключения к базе данных
- 🔍 Убедитесь, что PostgreSQL запущен
- ⚙️ Проверьте connection string в `appsettings.json`
- 🗄 Убедитесь, что база данных `productsdb` существует

### ❌ Ошибка миграций
```bash
# 🔄 Удалите папку Migrations и создайте заново
rmdir /s Migrations
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

<br />

<div>
  <p align='center'>
    <img src='https://media1.tenor.com/m/oKZVauJ1LWEAAAAd/anime-fern.gif' />
  </p>
  <h2 align='center'>хорошего дня 😊</h2>
</div>