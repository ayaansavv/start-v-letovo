\encoding UTF8
-- Для ученика: пользователь и базы для проекта команды на СВОЁМ компьютере.
-- Выполнить один раз (команда для своей ОС — в разделе «Установка» программы):
--   Windows:            psql -U postgres -f db/create-team-user.sql
--   macOS (Postgres.app): psql -d postgres -f db/create-team-user.sql
--   Linux:              sudo -u postgres psql < db/create-team-user.sql
--   PostgreSQL в Docker: docker exec -i pg psql -U postgres < db/create-team-user.sql
-- Создаёт:
--   teamproject      — база приложения (таблицы создаёт EF Core)
--   teamproject_sql  — песочница для SQL на уроке 3
-- Пароль teamproject_dev — только для учебного компьютера.

CREATE ROLE teamproject LOGIN PASSWORD 'teamproject_dev';
CREATE DATABASE teamproject OWNER teamproject;
CREATE DATABASE teamproject_sql OWNER teamproject;
