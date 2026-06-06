-- Script de creación de tablas para PostgreSQL

CREATE TABLE Estudiantes (
    estudiante_id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    fecha_nacimiento DATE NOT NULL
);

CREATE TABLE Cursos (
    curso_id SERIAL PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    descripcion TEXT,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NOT NULL
);

CREATE TABLE Inscripciones (
    inscripcion_id SERIAL PRIMARY KEY,
    estudiante_id INT NOT NULL,
    curso_id INT NOT NULL,
    CONSTRAINT fk_estudiante FOREIGN KEY(estudiante_id) REFERENCES Estudiantes(estudiante_id) ON DELETE CASCADE,
    CONSTRAINT fk_curso FOREIGN KEY(curso_id) REFERENCES Cursos(curso_id) ON DELETE CASCADE
);
