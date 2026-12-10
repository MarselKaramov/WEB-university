SET client_encoding TO 'UTF8';

DELETE FROM interviews;
DELETE FROM status_history;
DELETE FROM applications;
DELETE FROM users;
DELETE FROM posts;
DELETE FROM departments;
DELETE FROM roles;

INSERT INTO roles (id, code, name) VALUES
    (1, 'DepartmentHead', 'Руководитель подразделения'),
    (2, 'HRHead', 'Руководитель HR-отдела'),
    (3, 'HRSpecialist', 'HR-специалист'),
    (4, 'TechSpecialist', 'Технический специалист');

INSERT INTO departments (id, name) VALUES
    (1, 'Ланит-bpm'),
    (2, 'Отдел HR');

INSERT INTO posts (id, name) VALUES
    (1, 'Аналитик'),
    (2, 'Разработчик');

INSERT INTO users (id, login, password_hash, full_name, role_id, department_id) VALUES
    (1, 'ivanova', 'dev-hash', 'Иванова Анна', 1, 1),
    (2, 'petrova', 'dev-hash', 'Петрова Мария', 2, 2),
    (3, 'sidorov', 'dev-hash', 'Сидоров Павел', 3, 2),
    (4, 'kozlov', 'dev-hash', 'Козлов Илья', 4, 1);

INSERT INTO applications (
    id, number, title, description, post_id, department_id,
    status, created_at, created_by_user_id, hr_id, tech_id
) VALUES
    (1, 1, 'Нужен аналитик в проект', 'Открыть вакансию аналитика на проект внедрения', 1, 1, 'New', '2026-12-10 12:00:00', 1, NULL, NULL),
    (2, 2, 'Нужен разработчик', 'Открыть вакансию разработчика в команду внедрения', 2, 1, 'InProgress', '2026-12-09 09:00:00', 1, 3, NULL),
    (3, 3, 'Аналитик принят', 'Кандидат прошёл собеседование и принят на должность', 1, 1, 'Closed', '2026-12-08 15:00:00', 1, 3, 4),
    (4, 4, 'Вакансия отменена', 'Подбор разработчика остановлен по решению отдела', 2, 1, 'Cancelled', '2026-12-07 11:00:00', 1, 3, NULL);

SELECT setval(pg_get_serial_sequence('roles', 'id'), (SELECT MAX(id) FROM roles));
SELECT setval(pg_get_serial_sequence('departments', 'id'), (SELECT MAX(id) FROM departments));
SELECT setval(pg_get_serial_sequence('posts', 'id'), (SELECT MAX(id) FROM posts));
SELECT setval(pg_get_serial_sequence('users', 'id'), (SELECT MAX(id) FROM users));
SELECT setval(pg_get_serial_sequence('applications', 'id'), (SELECT MAX(id) FROM applications));
