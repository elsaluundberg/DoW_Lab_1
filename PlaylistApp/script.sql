-- Ta bort gamla tabeller om de finns (songs först eftersom den har FK till artists)
DROP TABLE IF EXISTS songs;
DROP TABLE IF EXISTS artists;

-- 1. Tabellen för artister
CREATE TABLE artists (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

-- 2. Tabellen för låtar (artist_id är främmande nyckel till artists)
CREATE TABLE songs (
    id         SERIAL PRIMARY KEY,
    name       VARCHAR(100) NOT NULL,
    album_name VARCHAR(100) NOT NULL,
    length     INT NOT NULL CHECK (length > 0),
    artist_id  INT NOT NULL REFERENCES artists(id) ON DELETE CASCADE
);

-- Index på FK:n gör JOIN och filtrering snabbare
CREATE INDEX idx_songs_artist_id ON songs(artist_id);

-- 3. Testartister
INSERT INTO artists (name) VALUES
('Dua Lipa'),
('The Weeknd'),
('Queen');

-- 4. Testlåtar kopplade till artist-id
INSERT INTO songs (name, album_name, length, artist_id) VALUES
('Levitating',        'Future Nostalgia', 203, 1),
('Don''t Start Now',  'Future Nostalgia', 183, 1),
('Save Your Tears',   'After Hours',      215, 2),
('Blinding Lights',   'After Hours',      200, 2),
('Bohemian Rhapsody', 'A Night at the Opera', 355, 3);

-- 5. Kontroll: ska ge fem rader med artistnamn
SELECT s.id, s.name, s.length, s.album_name, s.artist_id, a.name AS artist_name
FROM songs s
JOIN artists a ON a.id = s.artist_id
ORDER BY s.name;

SELECT * FROM artists;
SELECT * FROM songs;