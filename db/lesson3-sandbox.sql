-- Урок 3. Схема и данные Arena для упражнений по SQL.
-- Выполнять в базе arena_sql (НЕ в arena — там таблицы создаст EF Core на уроке 4).
-- Скрипт можно запускать повторно: он удаляет и заново создаёт таблицы.

DROP TABLE IF EXISTS matches, registrations, tournaments, players;

CREATE TABLE players (
    id       integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nickname varchar(30) NOT NULL UNIQUE,
    rating   integer NOT NULL DEFAULT 1200
);

CREATE TABLE tournaments (
    id          integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        varchar(100) NOT NULL UNIQUE,
    game        varchar(50) NOT NULL,
    max_players integer NOT NULL CHECK (max_players BETWEEN 2 AND 64),
    starts_at   timestamptz NOT NULL,
    status      varchar(20) NOT NULL DEFAULT 'Registration'
                CHECK (status IN ('Registration', 'InProgress', 'Finished'))
);

CREATE TABLE registrations (
    id            integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tournament_id integer NOT NULL REFERENCES tournaments(id) ON DELETE CASCADE,
    player_id     integer NOT NULL REFERENCES players(id) ON DELETE CASCADE,
    registered_at timestamptz NOT NULL DEFAULT now(),
    UNIQUE (tournament_id, player_id)              -- нельзя записаться дважды
);

CREATE TABLE matches (
    id            integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    tournament_id integer NOT NULL REFERENCES tournaments(id) ON DELETE CASCADE,
    round         integer NOT NULL,
    position      integer NOT NULL,
    player1_id    integer NOT NULL REFERENCES players(id),
    player2_id    integer REFERENCES players(id),  -- NULL: игрок проходит дальше без пары
    winner_id     integer REFERENCES players(id),
    UNIQUE (tournament_id, round, position),
    CHECK (winner_id IS NULL OR winner_id = player1_id
           OR (player2_id IS NOT NULL AND winner_id = player2_id))
);

CREATE INDEX ix_registrations_player ON registrations (player_id);

INSERT INTO players (nickname, rating) VALUES
    ('Kasparych', 1520), ('BlitzQueen', 1475), ('Knightmare', 1390), ('Pawnstar', 1330),
    ('e4_e5', 1290),     ('Gambit', 1240),     ('Rookie', 1185),     ('SpinMaster', 1410),
    ('Smash_Ivan', 1350), ('TopSpin', 1260);

INSERT INTO tournaments (name, game, max_players, starts_at, status) VALUES
    ('Шахматный блиц',               'Шахматы',              8, now() + interval '3 days',  'Registration'),
    ('Кубок по настольному теннису', 'Настольный теннис',   16, now() + interval '10 days', 'Registration'),
    ('Киберфутбол 1×1',              'Футбольный симулятор', 8, now() + interval '14 days', 'Registration'),
    ('Осенний шахматный турнир',     'Шахматы',              4, now() - interval '20 days', 'Finished');

INSERT INTO registrations (tournament_id, player_id) VALUES
    (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7),   -- блиц: 7 из 8
    (2, 8), (2, 9), (2, 10),                                    -- теннис: 3 из 16
    (4, 1), (4, 2), (4, 3), (4, 4);                             -- осенний турнир: 4 из 4

-- Сетка завершённого турнира: два полуфинала и финал
INSERT INTO matches (tournament_id, round, position, player1_id, player2_id, winner_id) VALUES
    (4, 1, 1, 1, 4, 1),     -- Kasparych обыграл Pawnstar
    (4, 1, 2, 2, 3, 3),     -- Knightmare обыграл BlitzQueen
    (4, 2, 1, 1, 3, 1);     -- финал: Kasparych — чемпион

-- Проверка: должно получиться 10 игроков, 4 турнира, 14 заявок, 3 матча
SELECT (SELECT count(*) FROM players)       AS players,
       (SELECT count(*) FROM tournaments)   AS tournaments,
       (SELECT count(*) FROM registrations) AS registrations,
       (SELECT count(*) FROM matches)       AS matches;
