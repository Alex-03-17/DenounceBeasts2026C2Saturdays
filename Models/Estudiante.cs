namespace GestorEvaluaciones.Api.Models;

public class Estudiante
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Matricula { get; set; } = string.Empty;

    public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();
}
