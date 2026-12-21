DROP TABLE IF EXISTS topic_progress, questions, topics, students CASCADE;

CREATE TABLE students (
    id          integer     GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nickname    varchar(30) NOT NULL UNIQUE,
    grade       smallint    NOT NULL CHECK (grade BETWEEN 7 AND 11),
    created_at  timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE topics (
    id             integer      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    subject        varchar(20)  NOT NULL CHECK (subject IN ('Математика', 'Геометрия', 'Информатика')),
    grade          smallint     NOT NULL CHECK (grade BETWEEN 7 AND 11),
    semester       smallint     NOT NULL CHECK (semester IN (1, 2)),
    title          varchar(150) NOT NULL,
    summary        text,
    read_more_url  varchar(300),
    sort_order     smallint     NOT NULL DEFAULT 1 CHECK (sort_order > 0),
    UNIQUE (subject, grade, title)
);

CREATE TABLE questions (
    id              integer     GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    topic_id        integer     NOT NULL REFERENCES topics(id) ON DELETE CASCADE,
    question_text   text        NOT NULL,
    correct_answer  varchar(50) NOT NULL,
    sort_order      smallint    NOT NULL DEFAULT 1 CHECK (sort_order > 0),
    UNIQUE (topic_id, sort_order)
);

CREATE TABLE topic_progress (
    id             integer     GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    student_id     integer     NOT NULL REFERENCES students(id) ON DELETE CASCADE,
    topic_id       integer     NOT NULL REFERENCES topics(id)   ON DELETE CASCADE,
    correct_count  smallint    NOT NULL CHECK (correct_count >= 0),
    total_count    smallint    NOT NULL CHECK (total_count > 0),
    checked_at     timestamptz NOT NULL DEFAULT now(),
    CHECK (correct_count <= total_count),
    UNIQUE (student_id, topic_id)
);

CREATE INDEX ix_topic_progress_topic ON topic_progress (topic_id);
