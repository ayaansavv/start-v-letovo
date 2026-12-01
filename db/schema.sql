-- Старт в Летово — схема базы данных (PostgreSQL 16)
-- Выполнять в песочнице teamproject_sql, НЕ в базе приложения teamproject.
-- Порядок запуска: schema.sql → seed.sql → queries.sql

-- Чтобы скрипт можно было запускать повторно, сначала удаляем старые таблицы.
DROP TABLE IF EXISTS topic_progress, questions, topics, students CASCADE;

-- 1. Ученик-новичок.
--    Истории: «Как новичок, поступивший в 9 класс, я хочу…»
--    Храним ник, а не ФИО: личных данных меньше.
CREATE TABLE students (
    id          integer     GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nickname    varchar(30) NOT NULL UNIQUE,
    grade       smallint    NOT NULL CHECK (grade BETWEEN 7 AND 11),  -- класс, в который поступил
    created_at  timestamptz NOT NULL DEFAULT now()
);

-- 2. Тема программы — главная сущность (список, создание, правка, удаление делает куратор).
--    Истории: «видеть список тем, которые уже прошли одноклассники».
--    Предмет и полугодие — фиксированные значения, поэтому это столбцы с CHECK,
--    а не отдельные таблицы (в MVP два предмета и два полугодия).
CREATE TABLE topics (
    id             integer      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    subject        varchar(20)  NOT NULL CHECK (subject IN ('Математика', 'Геометрия')),
    grade          smallint     NOT NULL CHECK (grade BETWEEN 7 AND 11),  -- в каком классе тему проходят
    semester       smallint     NOT NULL CHECK (semester IN (1, 2)),      -- полугодие
    title          varchar(150) NOT NULL,
    summary        text,                                                  -- коротко: что нужно знать
    read_more_url  varchar(300),                                          -- кнопка «Что почитать?» (может не быть)
    sort_order     smallint     NOT NULL DEFAULT 1 CHECK (sort_order > 0),
    UNIQUE (subject, grade, title)                                        -- одна тема не повторяется в классе
);

-- 3. Вопрос самотеста. У темы много вопросов (связь 1 : N).
--    Истории: «пройти тест по теме, чтобы объективно оценить свой уровень».
--    Ответ короткий (число или слово), поэтому вариантов ответа нет:
--    в ячейке одно значение, списков через запятую нет.
CREATE TABLE questions (
    id              integer     GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    topic_id        integer     NOT NULL REFERENCES topics(id) ON DELETE CASCADE,
    question_text   text        NOT NULL,
    correct_answer  varchar(50) NOT NULL,
    sort_order      smallint    NOT NULL DEFAULT 1 CHECK (sort_order > 0),
    UNIQUE (topic_id, sort_order)                                         -- порядок вопросов в теме не повторяется
);

-- 4. Результат самотеста — таблица-связка «ученик ↔ тема» (связь M : N).
--    Истории: «видеть отметки знаю / надо повторить после самотеста».
--    Статус НЕ храним: он вычисляется из correct_count и total_count.
--    «Не проверено» — это отсутствие строки, его тоже не храним.
CREATE TABLE topic_progress (
    id             integer     GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    student_id     integer     NOT NULL REFERENCES students(id) ON DELETE CASCADE,
    topic_id       integer     NOT NULL REFERENCES topics(id)   ON DELETE CASCADE,
    correct_count  smallint    NOT NULL CHECK (correct_count >= 0),
    total_count    smallint    NOT NULL CHECK (total_count > 0),
    checked_at     timestamptz NOT NULL DEFAULT now(),
    CHECK (correct_count <= total_count),
    UNIQUE (student_id, topic_id)                                         -- по теме хранится одна, последняя попытка
);

-- Индексы. PRIMARY KEY и UNIQUE создают индексы сами:
--   topics (subject, grade, title)        — покрывает поиск тем по предмету и классу;
--   questions (topic_id, sort_order)      — покрывает вопросы одной темы;
--   topic_progress (student_id, topic_id) — покрывает отметки одного ученика.
-- Для topic_progress.topic_id индекса нет, а при удалении темы каскад ищет строки
-- именно по нему, поэтому добавляем индекс вручную.
CREATE INDEX ix_topic_progress_topic ON topic_progress (topic_id);
