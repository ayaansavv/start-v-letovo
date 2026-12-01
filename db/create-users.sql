\encoding UTF8
-- Демо-проект Arena: пользователь и базы. Выполнить ОДИН раз от имени суперпользователя:
--   Windows:              psql -U postgres -f db/create-users.sql
--   macOS (Postgres.app): psql -d postgres -f db/create-users.sql
--   Linux:                sudo -u postgres psql < db/create-users.sql
--   PostgreSQL в Docker:  docker exec -i pg psql -U postgres < db/create-users.sql
-- В pgAdmin не запускать целиком: CREATE DATABASE не работает внутри пакета команд.
-- Создаёт:
--   arena      — база приложения (её таблицы создаёт EF Core миграциями на уроке 4)
--   arena_sql  — «песочница» для SQL на уроке 3 (таблицы создаёт скрипт lesson3-sandbox.sql)
-- Пароль arena_dev — только для учебного компьютера, не для реального сервера.

CREATE ROLE arena LOGIN PASSWORD 'arena_dev';
CREATE DATABASE arena OWNER arena;
CREATE DATABASE arena_sql OWNER arena;
