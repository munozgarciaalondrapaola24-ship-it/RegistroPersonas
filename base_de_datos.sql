-- Estructura de la base de datos (la aplicación la crea sola en escuela.db).
CREATE TABLE IF NOT EXISTS alumnos (
    id_alumno       INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre          TEXT    NOT NULL,
    apellido        TEXT    NOT NULL,
    edad            INTEGER NOT NULL,
    correo          TEXT    NOT NULL,
    numero_control  TEXT    NOT NULL DEFAULT '',
    carrera         TEXT    NOT NULL DEFAULT '',
    universidad     TEXT    NOT NULL DEFAULT '',
    semestre        INTEGER NOT NULL DEFAULT 0,
    promedio        REAL    NOT NULL DEFAULT 0,
    reprobadas      INTEGER NOT NULL DEFAULT 0,
    aprobadas       INTEGER NOT NULL DEFAULT 0
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_alumnos_control
    ON alumnos(numero_control) WHERE numero_control <> '';
