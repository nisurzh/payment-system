-- Учебные данные, идентификаторы соответствуют ЛР8.
BEGIN;
INSERT INTO counterparties (id, name) VALUES
    (2, 'ООО Связь'), (3, 'ООО Пример'), (4, 'ООО Поставщик')
ON CONFLICT (id) DO NOTHING;
INSERT INTO users (id, name, login, role) VALUES
    (2, 'Менеджер', 'manager', 'Manager'),
    (3, 'Руководитель отдела', 'head', 'DepartmentHead'),
    (5, 'Директор', 'director', 'Director'),
    (6, 'Другой директор', 'director2', 'Director')
ON CONFLICT (id) DO NOTHING;
INSERT INTO payment_requests (id, number, title, description, amount, status, counterparty_id, created_by_user_id, assignee_user_id, created_at) VALUES
    (1, 1001, 'Оплата услуг связи', 'Оплата услуг связи за месяц', 15000.00, 'New', 2, 2, NULL, '2026-11-16 09:00:00+03'),
    (2, 1002, 'Оплата аренды', 'Оплата аренды оборудования', 25000.00, 'InProgress', 3, 2, 5, '2026-11-17 10:00:00+03'),
    (3, 1003, 'Оплата поставки', 'Оплата поставки материалов', 42000.00, 'Closed', 4, 2, 5, '2026-11-18 11:00:00+03'),
    (4, 1004, 'Оплата доставки', 'Оплата доставки оборудования', 4500.00, 'Cancelled', 4, 2, NULL, '2026-11-19 12:00:00+03'),
    (5, 1005, 'Оплата интернета', 'Оплата доступа к сети за месяц', 3000.00, 'New', 2, 2, NULL, '2026-11-20 13:00:00+03')
ON CONFLICT (id) DO NOTHING;
-- Синхронизация последовательностей после вставки явных ID.
SELECT setval(pg_get_serial_sequence('counterparties','id'), (SELECT max(id) FROM counterparties));
SELECT setval(pg_get_serial_sequence('users','id'), (SELECT max(id) FROM users));
SELECT setval(pg_get_serial_sequence('payment_requests','id'), (SELECT max(id) FROM payment_requests));
COMMIT;
