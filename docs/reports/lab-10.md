# Лабораторная работа №10. EF Core: сервер пишет в базу

## Цель
Перевести REST API системы согласования заявок на оплату с хранения в оперативной памяти на PostgreSQL через EF Core.

## Реализация
Добавлены EF Core 8.0.11, Npgsql, AppDbContext и фабрика контекста для команд миграций. Контекст и PaymentService зарегистрированы как scoped. Сервис выполняет чтение и запись через DbContext, сохраняет изменения через SaveChanges. Запись выполняется в транзакции; блокировка таблицы предотвращает одновременное выделение одинакового номера и конфликтующие изменения статуса. Уникальность номера контролирует база; нарушение уникальности преобразуется в 409.

| C# | PostgreSQL |
|---|---|
| Id | id |
| Number | number |
| Title | title |
| Description | description |
| Amount | amount (numeric(12,2)) |
| Status | status |
| CounterpartyId | counterparty_id |
| CreatedByUserId | created_by_user_id |
| AssigneeUserId | assignee_user_id (NULL) |
| CreatedAt | created_at (timestamptz) |

Три таблицы соответствуют ЛР9. Уникальные ограничения номера и логина выражены уникальными индексами EF; дополнительные индексы внешних ключей создаются по соглашениям EF. Справочники заполняются миграцией, заявки первоначально отсутствуют. Исходные SQL-скрипты сохранены для ЛР9.

## Миграции и подключение
Отдельная база payment_system_ef создаётся в pgAdmin. Строка подключения задаётся локально через user-secrets, пароль не входит в репозиторий. Команды приведены в README. InitialCreate создаётся командой dotnet ef migrations add InitialCreate и применяется командой dotnet ef database update.

## Соответствие LINQ и SQL
```csharp
 db.PaymentRequests.Where(p => p.Status == "New")
     .OrderByDescending(p => p.CreatedAt).ToArray();
```
```sql
SELECT * FROM payment_requests WHERE status = 'New' ORDER BY created_at DESC;
```
Оба выражения выбирают новые заявки от самых свежих к старым.

## Результаты проверок

| Проверка | Фактический результат |
|---|---|
| Миграция | InitialCreate, три таблицы и история миграций |
| POST | 201 |
| GET списка | 200 |
| GET по id | 200 |
| PATCH assignee | 200, исполнитель 5 |
| PATCH status | 409 до назначения; 200 после назначения |
| GET отсутствующего id | 404 |
| POST короткой темы | 400 |
| Рестарт API | запись сохранилась |
| SQL в pgAdmin | запись присутствует |

До и после рестарта: id 1, number 1001, тема «Оплата аренды помещения», сумма 35000, статус InProgress, исполнитель 5.

### Миграция

![Миграция](../lab-10-screens/migration.png)

### Создание заявки

![Создание заявки](../lab-10-screens/created_2.png)

### Запрещённый переход

![Запрещённый переход](../lab-10-screens/error409_2.png)

### Назначение директора

![Назначение директора](../lab-10-screens/assignee_2.png)

### Изменение статуса

![Изменение статуса](../lab-10-screens/status_2.png)

### До перезапуска

![До перезапуска](../lab-10-screens/before_restart.png)

### После перезапуска

![После перезапуска](../lab-10-screens/after_restart.png)

### Запись в PostgreSQL

![Запись в PostgreSQL](../lab-10-screens/database.png)

### Несуществующая заявка

![Несуществующая заявка](../lab-10-screens/error404.png)

### Валидация

![Валидация](../lab-10-screens/error400_2.png)

### Список заявок

![Список заявок](../lab-10-screens/list.png)

## Вывод

Сервер сохраняет заявки в PostgreSQL через EF Core. Рестарт-тест подтверждает сохранность заявки, назначенного исполнителя и изменённого статуса.