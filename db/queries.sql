SET client_encoding TO 'UTF8';

-- Фильтр и сортировка.
SELECT number, title, status, created_at
FROM applications
WHERE status = 'New'
ORDER BY created_at DESC;

-- Название должности из справочника, не только post_id.
SELECT a.number, a.title, p.name AS post_name, a.status
FROM applications AS a
JOIN posts AS p ON p.id = a.post_id
ORDER BY a.created_at DESC;

-- Все четыре статуса отдельными группами.
SELECT status, COUNT(*) AS count
FROM applications
GROUP BY status
ORDER BY status;
