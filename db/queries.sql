-- Старт в Летово — запросы для экранов из макетов
-- В песочнице параметры подставлены числами и строками.
-- В приложении это будут параметры (ученик — тот, кто вошёл; тема — та, что выбрали).

-- 1. Экран «Главная → Выбери предмет».
--    По каждому предмету: сколько тем уже прошли одноклассники (темы младших классов),
--    сколько из них новичок проверил и сколько знает. Ученик: id = 1 (поступил в 9 класс).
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

-- 2. Экран «Карта тем по математике».
--    Темы, которые одноклассники прошли до класса новичка, по полугодиям,
--    со статусом: знаю / надо повторить / не проверено.
--    LEFT JOIN оставляет темы без попытки — для них статус «не проверено».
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

-- 3. Экран «Пройти самотест» по выбранной теме (id = 4, «Квадратные уравнения»).
--    Правильные ответы НЕ выбираем: их сверяет сервис на сервере,
--    в браузер они попадать не должны.
SELECT
    q.id,
    q.sort_order,
    q.question_text
FROM questions AS q
WHERE q.topic_id = 4
ORDER BY q.sort_order;

-- 4. Дополнительно: сохранить результат самотеста (этот запрос МЕНЯЕТ данные).
--    Если ученик проходит тест повторно, старая отметка обновляется, а не дублируется.
--    UNIQUE (student_id, topic_id) + ON CONFLICT защищают от двойной записи,
--    даже если ученик дважды быстро нажал «Отправить».
INSERT INTO topic_progress (student_id, topic_id, correct_count, total_count)
VALUES (1, 4, 2, 2)
ON CONFLICT (student_id, topic_id) DO UPDATE
SET correct_count = EXCLUDED.correct_count,
    total_count   = EXCLUDED.total_count,
    checked_at    = now();
