SELECT
    t.subject,
    COUNT(t.id)  AS topics_total,
    COUNT(tp.id) AS topics_checked,
    COUNT(CASE WHEN tp.correct_count * 100 >= tp.total_count * 80 THEN 1 END) AS topics_known
FROM topics AS t
JOIN students AS s ON s.id = 1
LEFT JOIN topic_progress AS tp
       ON tp.topic_id = t.id AND tp.student_id = s.id
WHERE t.grade < s.grade
GROUP BY t.subject
ORDER BY t.subject;

SELECT
    t.id,
    t.grade,
    t.semester,
    t.title,
    t.read_more_url,
    CASE
        WHEN tp.id IS NULL                                  THEN 'не проверено'
        WHEN tp.correct_count * 100 >= tp.total_count * 80  THEN 'знаю'
        ELSE 'надо повторить'
    END AS status
FROM topics AS t
JOIN students AS s ON s.id = 1
LEFT JOIN topic_progress AS tp
       ON tp.topic_id = t.id AND tp.student_id = s.id
WHERE t.subject = 'Математика'
  AND t.grade < s.grade
ORDER BY t.grade, t.semester, t.sort_order;

SELECT
    q.id,
    q.sort_order,
    q.question_text
FROM questions AS q
WHERE q.topic_id = 4
ORDER BY q.sort_order;

INSERT INTO topic_progress (student_id, topic_id, correct_count, total_count)
VALUES (1, 4, 2, 2)
ON CONFLICT (student_id, topic_id) DO UPDATE
SET correct_count = EXCLUDED.correct_count,
    total_count   = EXCLUDED.total_count,
    checked_at    = now();
