INSERT INTO students (nickname, grade)
SELECT 'student_' || n, 9
FROM generate_series(1, 50) AS n;

INSERT INTO topics (subject, grade, semester, title, sort_order)
SELECT 'Математика', 7 + n % 5, 1 + n % 2, 'Тема ' || n, 1 + n % 100
FROM generate_series(1, 2000) AS n;

INSERT INTO topic_progress (student_id, topic_id, correct_count, total_count)
SELECT s.id, t.id, (s.id + t.id) % 3, 2
FROM students AS s
CROSS JOIN topics AS t
WHERE s.nickname LIKE 'student%';

ANALYZE topic_progress;

EXPLAIN ANALYZE
SELECT * FROM topic_progress WHERE topic_id = 1000;

DROP INDEX ix_topic_progress_topic;

EXPLAIN ANALYZE
SELECT * FROM topic_progress WHERE topic_id = 1000;

CREATE INDEX ix_topic_progress_topic ON topic_progress (topic_id);

DELETE FROM topics WHERE title LIKE 'Тема %';
DELETE FROM students WHERE nickname LIKE 'student%';
