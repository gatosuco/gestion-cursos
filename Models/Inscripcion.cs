namespace GestionCursos.Models
{
    public class Inscripcion
    {
        public int InscripcionId { get; set; }
        public int EstudianteId { get; set; }
        public int CursoId { get; set; }
        
        // Propiedades auxiliares para mostrar en la lista
        public string EstudianteNombre { get; set; }
        public string CursoNombre { get; set; }
    }
}
