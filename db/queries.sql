-- 1. Фильтр и сортировка новых заявок.
SELECT number, title, status, created_at
FROM payment_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. Сортировка всех заявок по сумме оплаты.
SELECT number, title, amount, status
FROM payment_requests
ORDER BY amount DESC, number;

-- 3. JOIN: названия контрагентов вместо идентификаторов.
SELECT p.number, p.title, c.name AS counterparty_name, p.amount, p.status
FROM payment_requests AS p
JOIN counterparties AS c ON c.id = p.counterparty_id
ORDER BY p.created_at DESC;

-- 4. GROUP BY: сводка количества заявок по статусам.
SELECT status, COUNT(*) AS count
FROM payment_requests
GROUP BY status
ORDER BY status;
