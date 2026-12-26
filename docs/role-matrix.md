# Матрица ролей

Аутентификация: JWT Bearer, срок 1 час. Субъект токена — ID пользователя. Заголовок X-User-Id больше не используется. Права проверяет сервер.

| Действие | Менеджер | Руководитель отдела | Директор | Гость |
|---|---|---|---|---|
| POST /api/payment-requests | 201 | 403 | 403 | 401 |
| GET /api/payment-requests | Свои созданные | Все | Свои назначенные | 401 |
| GET /api/payment-requests/{id} | Свои созданные | Все | Свои назначенные | 401 |
| PATCH /api/payment-requests/{id}/assignee | 403 | 200, только New | 403 | 401 |
| PATCH /api/payment-requests/{id}/status: InProgress, Closed | 403 | 403 | 200, если назначен и переход допустим | 401 |
| PATCH /api/payment-requests/{id}/status: Cancelled | 403 | New → Cancelled | InProgress → Cancelled своей заявки | 401 |
| PATCH статуса чужой заявки директором | — | — | 403 | 401 |
| GET /api/directors | 403 | 200 | 403 | 401 |
| GET /api/counterparties | 200 | 200 | 200 | 401 |

Если роль и принадлежность позволяют выполнить действие, но состояние не допускает переход, возвращается 409. Отсутствующий ID — 404. Служебные /health и /info открыты.

Учебные учётки (создаются миграцией InitialCreate; отсутствующие хэши заполняются при запуске Development): manager (2), head (3), director (5), director2 (6). Пароль для каждой — `DemoPay11!` (только учебный). PasswordHasher ASP.NET Identity формирует солёные хэши; в БД хранится password_hash, а не пароль.

Сценарии доказательства приведены в [отчёте ЛР11](reports/lab-11.md).
