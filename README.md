# BlogApp

ASP.NET Core MVC приложение для ведения блога.

## Возможности

- Создание и редактирование постов
- Управление тегами
- Система комментариев
- Подписка на обновления
- Регистрация и аутентификация пользователей
- Система ролей (администратор, пользователь)

## Требования

- .NET 10.0 SDK
- SQLite (встроен, не требует установки)

## Установка и запуск

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd <folder-name>
```

> Примечание: после клонирования переименуйте файл решения, если он называется нестандартно:
> ```bash
> mv asp1.sln BlogApp.sln
> ```

### 2. Восстановление зависимостей

```bash
dotnet restore
```

### 3. Настройка конфигурации

Скопируйте пример конфигурации:

```bash
cp appsettings.example.json appsettings.json
```

При необходимости отредактируйте `appsettings.json`.

### 4. Применение миграций базы данных

```bash
dotnet ef database update
```

### 5. Запуск приложения

```bash
dotnet run
```

Приложение будет доступно по адресу: `https://localhost:5001`

## Конфигурация

Строка подключения к базе данных находится в файле `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=BlogApp.db"
}
```

По умолчанию используется SQLite база данных `BlogApp.db`.

## Структура проекта

- `Controllers/` - контроллеры MVC
- `Models/` - модели данных
- `Views/` - представления Razor
- `Data/` - контекст базы данных и миграции Entity Framework
- `wwwroot/` - статические файлы (CSS, JS, изображения)

## Дополнительные команды

### Сборка проекта

```bash
dotnet build
```

### Создание миграции

```bash
dotnet ef migrations add <MigrationName>
```

### Применение миграций

```bash
dotnet ef database update
```

### Удаление миграции

```bash
dotnet ef migrations remove
```

### Публикация приложения

```bash
dotnet publish -c Release
```

## Роли пользователей

- **Admin** - полный доступ к управлению контентом
- **User** - может создавать посты и комментарии

## Лицензия

MIT License