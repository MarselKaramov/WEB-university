SET client_encoding TO 'UTF8';

-- Фильтр и сортировка.
SELECT a.number, a.title, s.code AS status, a.created_at
FROM applications AS a
JOIN application_statuses AS s ON s.id = a.status_id
WHERE s.code = 'New'
ORDER BY a.created_at DESC;

-- Название должности из справочника, не только post_id.
SELECT a.number, a.title, p.name AS post_name, s.code AS status
FROM applications AS a
JOIN posts AS p ON p.id = a.post_id
JOIN application_statuses AS s ON s.id = a.status_id
ORDER BY a.created_at DESC;

-- Все четыре статуса отдельными группами.
SELECT s.code AS status, COUNT(*) AS count
FROM applications AS a
JOIN application_statuses AS s ON s.id = a.status_id
GROUP BY s.code
ORDER BY s.code;
