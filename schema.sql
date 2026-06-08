-- Unidad 6 — CRUD sin Entity Framework (SQLite)
--
-- Este es el schema de referencia de la tabla 'animales'. El proyecto lo
-- ejecuta solo al arrancar (ver AnimalRepository.InicializarBaseSiHaceFalta),
-- asi que no hace falta correrlo a mano: SQLite crea el archivo animales.db
-- la primera vez que la app se conecta.
--
-- Lo importante de fondo: este schema vive SEPARADO de la clase Animal de C#.
-- Nadie garantiza que la tabla y la clase coincidan. Mantener esa
-- correspondencia es trabajo manual, y es uno de los problemas que Entity
-- Framework resuelve con migraciones.

CREATE TABLE IF NOT EXISTS animales (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,  -- entero autoincremental
    especie     TEXT    NOT NULL,                    -- texto
    sexo        TEXT    NOT NULL,                    -- 'M' o 'H'
    reserva     TEXT    NOT NULL,                    -- de que reserva salio
    energia     INTEGER NOT NULL,                    -- entero
    fecha_alta  TEXT    NOT NULL DEFAULT (datetime('now'))  -- cuando se registro
);

-- Datos de ejemplo (se cargan solo si la tabla esta vacia).
INSERT INTO animales (especie, sexo, reserva, energia) VALUES
    ('leon',     'M', 'serengeti',  80),
    ('leon',     'H', 'masai_mara',  75),
    ('tortuga',  'H', 'galapagos',   40),
    ('pinguino', 'M', 'patagonia',   60);
