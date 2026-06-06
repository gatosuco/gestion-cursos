using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Npgsql;
using GestionCursos.Models;
using System.Collections.Generic;

namespace GestionCursos.Pages;

public class IndexModel : PageModel
{
    private readonly string _connectionString;

    public IndexModel(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PostgresConnection");
    }

    public List<Estudiante> Estudiantes { get; set; } = new();
    public List<Curso> Cursos { get; set; } = new();
    public List<Inscripcion> Inscripciones { get; set; } = new();

    [BindProperty]
    public Estudiante NuevoEstudiante { get; set; } = new();

    [BindProperty]
    public Curso NuevoCurso { get; set; } = new();

    [BindProperty]
    public int EstudianteIdInscripcion { get; set; }

    [BindProperty]
    public int CursoIdInscripcion { get; set; }

    [TempData]
    public string MensajeError { get; set; }

    public void OnGet()
    {
        CargarDatos();
    }

    private void CargarDatos()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        // Cargar Estudiantes
        using (var cmd = new NpgsqlCommand("SELECT * FROM Estudiantes ORDER BY estudiante_id DESC", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Estudiantes.Add(new Estudiante
                {
                    EstudianteId = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellido = reader.GetString(2),
                    Email = reader.GetString(3),
                    FechaNacimiento = reader.GetDateTime(4)
                });
            }
        }

        // Cargar Cursos
        using (var cmd = new NpgsqlCommand("SELECT * FROM Cursos ORDER BY curso_id DESC", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Cursos.Add(new Curso
                {
                    CursoId = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    FechaInicio = reader.GetDateTime(3),
                    FechaFin = reader.GetDateTime(4)
                });
            }
        }

        // Cargar Inscripciones con Nombres
        var sqlInscripciones = @"
            SELECT i.inscripcion_id, i.estudiante_id, i.curso_id, e.nombre || ' ' || e.apellido, c.nombre 
            FROM Inscripciones i
            JOIN Estudiantes e ON i.estudiante_id = e.estudiante_id
            JOIN Cursos c ON i.curso_id = c.curso_id
            ORDER BY i.inscripcion_id DESC";

        using (var cmd = new NpgsqlCommand(sqlInscripciones, conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Inscripciones.Add(new Inscripcion
                {
                    InscripcionId = reader.GetInt32(0),
                    EstudianteId = reader.GetInt32(1),
                    CursoId = reader.GetInt32(2),
                    EstudianteNombre = reader.GetString(3),
                    CursoNombre = reader.GetString(4)
                });
            }
        }
    }

    public IActionResult OnPostRegistrarEstudiante()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("INSERT INTO Estudiantes (nombre, apellido, email, fecha_nacimiento) VALUES (@n, @a, @e, @f)", conn);
        cmd.Parameters.AddWithValue("n", NuevoEstudiante.Nombre);
        cmd.Parameters.AddWithValue("a", NuevoEstudiante.Apellido);
        cmd.Parameters.AddWithValue("e", NuevoEstudiante.Email);
        cmd.Parameters.AddWithValue("f", NuevoEstudiante.FechaNacimiento);
        cmd.ExecuteNonQuery();

        return RedirectToPage();
    }

    public IActionResult OnPostRegistrarCurso()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("INSERT INTO Cursos (nombre, descripcion, fecha_inicio, fecha_fin) VALUES (@n, @d, @fi, @ff)", conn);
        cmd.Parameters.AddWithValue("n", NuevoCurso.Nombre);
        cmd.Parameters.AddWithValue("d", NuevoCurso.Descripcion ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("fi", NuevoCurso.FechaInicio);
        cmd.Parameters.AddWithValue("ff", NuevoCurso.FechaFin);
        cmd.ExecuteNonQuery();

        return RedirectToPage();
    }

    public IActionResult OnPostInscribir()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("INSERT INTO Inscripciones (estudiante_id, curso_id) VALUES (@e, @c)", conn);
        cmd.Parameters.AddWithValue("e", EstudianteIdInscripcion);
        cmd.Parameters.AddWithValue("c", CursoIdInscripcion);
        cmd.ExecuteNonQuery();

        return RedirectToPage();
    }

    public IActionResult OnPostEliminarEstudiante(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        // Validar si tiene inscripciones
        using (var cmdCheck = new NpgsqlCommand("SELECT COUNT(*) FROM Inscripciones WHERE estudiante_id = @id", conn))
        {
            cmdCheck.Parameters.AddWithValue("id", id);
            long count = (long)cmdCheck.ExecuteScalar();
            if (count > 0)
            {
                MensajeError = "No se puede eliminar el estudiante porque tiene inscripciones activas.";
                return RedirectToPage();
            }
        }

        using var cmd = new NpgsqlCommand("DELETE FROM Estudiantes WHERE estudiante_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        return RedirectToPage();
    }

    public IActionResult OnPostEliminarCurso(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        // Validar si tiene inscripciones
        using (var cmdCheck = new NpgsqlCommand("SELECT COUNT(*) FROM Inscripciones WHERE curso_id = @id", conn))
        {
            cmdCheck.Parameters.AddWithValue("id", id);
            long count = (long)cmdCheck.ExecuteScalar();
            if (count > 0)
            {
                MensajeError = "No se puede eliminar el curso porque tiene estudiantes inscritos.";
                return RedirectToPage();
            }
        }

        using var cmd = new NpgsqlCommand("DELETE FROM Cursos WHERE curso_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        return RedirectToPage();
    }

    public IActionResult OnPostEliminarInscripcion(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM Inscripciones WHERE inscripcion_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        return RedirectToPage();
    }
}
