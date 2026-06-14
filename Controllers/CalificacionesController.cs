using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorEvaluaciones.Api.Data;
using GestorEvaluaciones.Api.DTOs;
using GestorEvaluaciones.Api.Models;

namespace GestorEvaluaciones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalificacionesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CalificacionesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CalificacionDto>>> GetCalificaciones()
    {
        var calificaciones = await _context.Calificaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Evaluacion)
            .Select(c => new CalificacionDto
            {
                Id = c.Id,
                Nota = c.Nota,
                FechaRegistro = c.FechaRegistro,
                EstudianteId = c.EstudianteId,
                EstudianteNombre = c.Estudiante != null
                    ? c.Estudiante.Nombre + " " + c.Estudiante.Apellido
                    : null,
                EvaluacionId = c.EvaluacionId,
                EvaluacionTitulo = c.Evaluacion != null ? c.Evaluacion.Titulo : null
            })
            .ToListAsync();

        return Ok(calificaciones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CalificacionDto>> GetCalificacion(int id)
    {
        var calificacion = await _context.Calificaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Evaluacion)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (calificacion == null)
            return NotFound();

        var dto = new CalificacionDto
        {
            Id = calificacion.Id,
            Nota = calificacion.Nota,
            FechaRegistro = calificacion.FechaRegistro,
            EstudianteId = calificacion.EstudianteId,
            EstudianteNombre = calificacion.Estudiante != null
                ? calificacion.Estudiante.Nombre + " " + calificacion.Estudiante.Apellido
                : null,
            EvaluacionId = calificacion.EvaluacionId,
            EvaluacionTitulo = calificacion.Evaluacion?.Titulo
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<CalificacionDto>> CreateCalificacion(CreateCalificacionDto dto)
    {
        var estudianteExiste = await _context.Estudiantes.AnyAsync(e => e.Id == dto.EstudianteId);
        if (!estudianteExiste)
            return BadRequest($"No existe un estudiante con el Id {dto.EstudianteId}.");

        var evaluacionExiste = await _context.Evaluaciones.AnyAsync(e => e.Id == dto.EvaluacionId);
        if (!evaluacionExiste)
            return BadRequest($"No existe una evaluacion con el Id {dto.EvaluacionId}.");

        var calificacion = new Calificacion
        {
            Nota = dto.Nota,
            FechaRegistro = DateTime.Now,
            EstudianteId = dto.EstudianteId,
            EvaluacionId = dto.EvaluacionId
        };

        _context.Calificaciones.Add(calificacion);
        await _context.SaveChangesAsync();

        var result = new CalificacionDto
        {
            Id = calificacion.Id,
            Nota = calificacion.Nota,
            FechaRegistro = calificacion.FechaRegistro,
            EstudianteId = calificacion.EstudianteId,
            EvaluacionId = calificacion.EvaluacionId
        };

        return CreatedAtAction(nameof(GetCalificacion), new { id = calificacion.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCalificacion(int id, UpdateCalificacionDto dto)
    {
        var calificacion = await _context.Calificaciones.FindAsync(id);

        if (calificacion == null)
            return NotFound();

        var estudianteExiste = await _context.Estudiantes.AnyAsync(e => e.Id == dto.EstudianteId);
        if (!estudianteExiste)
            return BadRequest($"No existe un estudiante con el Id {dto.EstudianteId}.");

        var evaluacionExiste = await _context.Evaluaciones.AnyAsync(e => e.Id == dto.EvaluacionId);
        if (!evaluacionExiste)
            return BadRequest($"No existe una evaluacion con el Id {dto.EvaluacionId}.");

        calificacion.Nota = dto.Nota;
        calificacion.EstudianteId = dto.EstudianteId;
        calificacion.EvaluacionId = dto.EvaluacionId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCalificacion(int id)
    {
        var calificacion = await _context.Calificaciones.FindAsync(id);

        if (calificacion == null)
            return NotFound();

        _context.Calificaciones.Remove(calificacion);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
