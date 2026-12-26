-- Отдельная отрицательная проверка. В seed.sql не входит.
-- Ожидается SQLSTATE 23514 (нарушение CHECK).
-- Явный ID не изменяет последовательность. Выполнять отдельно.
INSERT INTO payment_requests (id, number, title, description, amount, status, counterparty_id, created_by_user_id)
VALUES (999999, 999999, 'Проверка статуса', 'Проверка ограничения статуса', 100.00, 'Done', 2, 2);
