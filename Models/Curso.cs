namespace GestorEvaluaciones.Api.Models;

public class Curso
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Codigo { get; set; } = string.Empty;

    public int Creditos { get; set; }

    public ICollection<Evaluacion> Evaluaciones { get; set; } = new List<Evaluacion>();
}
