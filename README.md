# Веб-система согласования заявок на оплату

Суржиков Никита · ТРИС-3-23 · КГЭУ · 2026/2027.

Система для отдела реализации BTL-агентства «Мастерминд»: менеджер создаёт заявку, руководитель назначает директора, директор принимает заявку в работу и фиксирует решение. Реальный банковский платёж не выполняется.

## Стек и порты

| Узел | Технологии | Адрес |
|---|---|---|
| Клиент | Node.js LTS (22.12+ совместимая версия), npm, Vue 3, Vite 6, Vue Router, JavaScript | http://127.0.0.1:5173 |
| API | .NET 8 SDK, ASP.NET Core, EF Core/Npgsql/JWT 8.0.11, Swagger | http://localhost:5000 |
| База | PostgreSQL 17 или совместимая версия, pgAdmin/psql | localhost:5432, payment_system_ef |

Точные версии JS в `frontend/package-lock.json`. CORS допускает `http://127.0.0.1:5173` и `http://localhost:5173`; Vite слушает 127.0.0.1. Рабочий режим без mock.

## Запуск с чистого рабочего места (Windows)

1. Установить .NET 8 SDK, Node.js LTS, PostgreSQL с pgAdmin. Запустить PostgreSQL. В pgAdmin создать пустую базу `payment_system_ef`, owner `postgres`. Если база уже есть, сохранить её. Не выполнять `db/schema.sql` и `db/seed.sql` в этой базе: они относятся к отдельной учебной базе ЛР9.
2. Открыть CMD в папке `backend`. Проверить `dotnet --list-sdks`, `dotnet ef --version`. Если EF CLI не установлен, выполнить `dotnet tool install --global dotnet-ef --version 8.0.11`; если установлен несовместимый — `dotnet tool update --global dotnet-ef --version 8.0.11`.
3. В этой же папке выполнить `dotnet restore`. При первом запуске настроить User Secrets (идентификатор уже в csproj). Заменить `YOUR_LOCAL_PASSWORD` своим паролем PostgreSQL. Если настройки уже есть, повторять не нужно. Если пароль содержит специальные символы CMD или строки подключения, использовать корректное экранирование либо установить секрет локально через редактор User Secrets.

```cmd
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=payment_system_ef;Username=postgres;Password=YOUR_LOCAL_PASSWORD"
powershell -NoProfile -Command "$b=New-Object byte[] 32; $r=[System.Security.Cryptography.RandomNumberGenerator]::Create(); $r.GetBytes($b); dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String($b))"
```

Не публиковать вывод этих команд. Секреты хранятся вне репозитория. При запуске на другом компьютере создаются свои секреты.

4. Применить имеющиеся миграции и запустить сервер:

```cmd
dotnet build
dotnet ef database update
dotnet run --launch-profile http
```

Новые миграции создавать не нужно. Development заполняет отсутствующие хэши учебных учёток через PasswordHasher. Swagger: http://localhost:5000/swagger/index.html . `/health` проверяет доступность процесса, не факт создания записи. Не закрывать CMD.

5. Во втором CMD из `frontend`:

```cmd
copy .env.example .env
npm ci
npm run dev
```

В `.env` должны быть `VITE_USE_MOCK=false`, `VITE_API_BASE_URL=http://localhost:5000`, остальные тестовые флаги false. После изменения `.env` перезапустить Vite. Открыть http://127.0.0.1:5173/login .

Для повторного запуска на уже подготовленном ПК достаточно `dotnet run --launch-profile http` в backend и `npm run dev` в frontend (после установки зависимостей). При занятых портах остановить старые экземпляры, не менять порты без изменения конфигурации. BAT-файлы — вспомогательные, не заменяют первоначальную настройку секретов и миграций.

## Учебные учётки

| Логин | Роль | ID |
|---|---|---|
| manager | Менеджер | 2 |
| head | Руководитель отдела | 3 |
| director | Директор | 5 |
| director2 | Другой директор | 6 |

Общий учебный пароль: `DemoPay11!` — только для этого локального стенда. В БД — хэши PasswordHasher. Не использовать этот пароль для реальных аккаунтов. JWT хранится в памяти Vue; после F5 войти снова. Для Swagger: POST /api/auth/login, скопировать token, Authorize (без префикса Bearer), для смены пользователя сначала Logout. X-User-Id более не определяет личность.

## Проверочный сценарий

1. Войти manager, F12 → Network → Fetch/XHR → Keep log. Создать заявку: тема «Оплата рекламных материалов», описание «Оплата изготовления рекламных материалов по договору», контрагент 2, сумма 18000. Найти POST 201 и Response; записать id и number.
2. Выйти, войти head. На той же записи выбрать директора (5) → Назначить. PATCH 200; статус New, исполнитель 5.
3. Выйти, войти director. На той же записи нажать В работу. PATCH 200; статус InProgress. В pgAdmin, в базе `payment_system_ef`, выполнить запрос (заменить 0 фактическим id):

```sql
SELECT id, number, title, amount, status, assignee_user_id
FROM payment_requests WHERE id = 0;
```

4. В Swagger без токена выполнить корректный POST → 401. Войти director2, отправить PATCH статуса той же заявки → 403. Не раскрывать токен на скриншотах.
5. Остановить API Ctrl+C, запустить снова, обновить UI и войти director. Сравнить id, номер, статус и исполнителя. Не править данные вручную.

ЛР12 подтверждена на id=4, number=1004. ЛР13 — повтор на новой записи; [план демо и чеклист](docs/predefense-check.md), [приёмка](docs/acceptance-check.md), [известные дефекты](docs/known-defects.md), [матрица ролей](docs/role-matrix.md), [пояснительная записка](docs/kursovaya-zapiska.md). Повтор ЛР13 подтверждён на id=5, number=1005; независимый запуск и время репетиции пока не подтверждены.

## История лабораторных работ

Все отчёты сохранены. Режимы ЛР3–10 являются историческими этапами разработки, не инструкцией для текущего API.

| № | Тема | Документация |
|---|---|---|
| 1 | Предметная область и требования | [Требования](docs/lab-01-requirements.md) |
| 2 | Архитектура и модель данных | [Архитектура](docs/architecture.md) |
| 3 | Vue 3: каркас и три экрана | [Отчёт](docs/reports/lab-03.md) |
| 4 | Vue 3: компоненты и маршруты | [Отчёт](docs/reports/lab-04.md) |
| 5 | Vue 3: форма и список в памяти | [Отчёт](docs/reports/lab-05.md) |
| 6 | Vue 3: клиент API и mock | [Отчёт](docs/reports/lab-06.md) |
| 7 | ASP.NET Core: каркас Web API | [Отчёт](docs/reports/lab-07.md) |
| 8 | REST: заявки и валидация | [Отчёт](docs/reports/lab-08.md) |
| 9 | PostgreSQL и SQL | [Отчёт](docs/reports/lab-09.md) |
| 10 | EF Core: сервер пишет в базу | [Отчёт](docs/reports/lab-10.md) |
| 11 | Вход и права доступа | [Отчёт](docs/reports/lab-11.md) |
| 12 | Сквозная сборка | [Отчёт](docs/reports/lab-12.md) |
| 13 | Предзащита | [Отчёт](docs/reports/lab-13.md) |

Дополнительно: [заявка на тему](docs/project-proposal.md), [модель данных](docs/data-model.md), [контракт API ЛР2](docs/api-contract.md), [матрица требований](docs/requirements-matrix.md).

## Исторические проверки

**ЛР6:** в `frontend/.env` временно установить `VITE_USE_MOCK=true`, `VITE_MOCK_FORCE500=false`, `VITE_MOCK_EMPTY=false`, `VITE_TEST_SERVER_VALIDATION=false`, перезапустить Vite. В этом режиме вход не требуется, открывать `/` и `/new`. Для 400 включить VITE_TEST_SERVER_VALIDATION, для 500 — VITE_MOCK_FORCE500, для пустого списка — VITE_MOCK_EMPTY. Для отсутствия связи в реальном режиме войти, остановить API и перейти с /new на «Список» или отправить уже заполненную форму без F5. После тестов вернуть `.env.example` и перезапустить. См. [отчёт ЛР6](docs/reports/lab-06.md). Проверка логики mock: `node --test frontend/tests/mock.test.js` из корня. Mock хранит записи в памяти Vite.

**ЛР8:** [историческая коллекция](docs/api-collection/payments.postman_collection.json) с X-User-Id предназначена для версии ЛР8–10; для текущей версии используйте [JWT-коллекцию](docs/api-collection/payments-auth.postman_collection.json). В Development корректный POST от менеджера с X-Debug-Failure:true демонстрирует обработку 500, обычный режим false.

**ЛР9:** создать отдельную БД `payment_system`. Выполнить db/schema.sql дважды, db/seed.sql, каждый SELECT из db/queries.sql отдельно; db/check_status.sql — ожидаемый отказ CHECK. Не использовать эти скрипты вместо EF-миграций в payment_system_ef. Пароль тот, что задан при установке PostgreSQL, в файл не кладём.

**ЛР10–11:** обе миграции InitialCreate и AddPasswordHash уже в backend/Migrations; не пересоздавать. Исторический режим работы ЛР10 без JWT заменён реальным входом.

## Публикация

В Git включать frontend/src, package.json, package-lock.json, .env.example, backend с Migrations, db, docs, README, .gitignore и BAT-файлы. Не включать .env, node_modules, dist, bin, obj, дампы, ключи JWT, пароль PostgreSQL. При загрузке через веб интерфейс GitHub .gitignore автоматически не фильтрует файлы: использовать чистый архив. Перед загрузкой проверить ссылки и изображения; не публиковать токены. Ссылка: https://github.com/nisurzh/payment-system . После публикации вписать фактический commit в пояснительную записку.
