using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorEvaluaciones.Api.Data;
using GestorEvaluaciones.Api.DTOs;
using GestorEvaluaciones.Api.Models;

namespace GestorEvaluaciones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EstudiantesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstudianteDto>>> GetEstudiantes()
    {
        var estudiantes = await _context.Estudiantes
            .Select(e => new EstudianteDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                Email = e.Email,
                Matricula = e.Matricula
            })
            .ToListAsync();

        return Ok(estudiantes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EstudianteDto>> GetEstudiante(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
            return NotFound();

        var dto = new EstudianteDto
        {
            Id = estudiante.Id,
            Nombre = estudiante.Nombre,
            Apellido = estudiante.Apellido,
            Email = estudiante.Email,
            Matricula = estudiante.Matricula
        };

        return Ok(dto);
    }

    [HttpGet("{id}/promedio")]
    public async Task<ActionResult<PromedioEstudianteDto>> GetPromedio(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
            return NotFound();

        var calificaciones = await _context.Calificaciones
            .Where(c => c.EstudianteId == id)
            .ToListAsync();

        var reporte = new PromedioEstudianteDto
        {
            EstudianteId = estudiante.Id,
            EstudianteNombre = $"{estudiante.Nombre} {estudiante.Apellido}",
            CantidadCalificaciones = calificaciones.Count,
            Promedio = calificaciones.Count > 0
                ? Math.Round(calificaciones.Average(c => c.Nota), 2)
                : 0
        };

        return Ok(reporte);
    }

    [HttpPost]
    public async Task<ActionResult<EstudianteDto>> CreateEstudiante(CreateEstudianteDto dto)
    {
        var estudiante = new Estudiante
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Email = dto.Email,
            Matricula = dto.Matricula
        };

        _context.Estudiantes.Add(estudiante);
        await _context.SaveChangesAsync();

        var result = new EstudianteDto
        {
            Id = estudiante.Id,
            Nombre = estudiante.Nombre,
            Apellido = estudiante.Apellido,
            Email = estudiante.Email,
            Matricula = estudiante.Matricula
        };

        return CreatedAtAction(nameof(GetEstudiante), new { id = estudiante.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEstudiante(int id, UpdateEstudianteDto dto)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
            return NotFound();

        estudiante.Nombre = dto.Nombre;
        estudiante.Apellido = dto.Apellido;
        estudiante.Email = dto.Email;
        estudiante.Matricula = dto.Matricula;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEstudiante(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
            return NotFound();

        _context.Estudiantes.Remove(estudiante);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
