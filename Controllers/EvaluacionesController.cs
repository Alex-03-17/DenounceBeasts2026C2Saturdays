using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorEvaluaciones.Api.Data;
using GestorEvaluaciones.Api.DTOs;
using GestorEvaluaciones.Api.Models;

namespace GestorEvaluaciones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EvaluacionesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EvaluacionesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EvaluacionDto>>> GetEvaluaciones()
    {
        var evaluaciones = await _context.Evaluaciones
            .Include(e => e.Curso)
            .Select(e => new EvaluacionDto
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Tipo = e.Tipo,
                Ponderacion = e.Ponderacion,
                FechaEntrega = e.FechaEntrega,
                CursoId = e.CursoId,
                CursoNombre = e.Curso != null ? e.Curso.Nombre : null
            })
            .ToListAsync();

        return Ok(evaluaciones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EvaluacionDto>> GetEvaluacion(int id)
    {
        var evaluacion = await _context.Evaluaciones
            .Include(e => e.Curso)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (evaluacion == null)
            return NotFound();

        var dto = new EvaluacionDto
        {
            Id = evaluacion.Id,
            Titulo = evaluacion.Titulo,
            Tipo = evaluacion.Tipo,
            Ponderacion = evaluacion.Ponderacion,
            FechaEntrega = evaluacion.FechaEntrega,
            CursoId = evaluacion.CursoId,
            CursoNombre = evaluacion.Curso?.Nombre
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<EvaluacionDto>> CreateEvaluacion(CreateEvaluacionDto dto)
    {
        var cursoExiste = await _context.Cursos.AnyAsync(c => c.Id == dto.CursoId);
        if (!cursoExiste)
            return BadRequest($"No existe un curso con el Id {dto.CursoId}.");

        var evaluacion = new Evaluacion
        {
            Titulo = dto.Titulo,
            Tipo = dto.Tipo,
            Ponderacion = dto.Ponderacion,
            FechaEntrega = dto.FechaEntrega,
            CursoId = dto.CursoId
        };

        _context.Evaluaciones.Add(evaluacion);
        await _context.SaveChangesAsync();

        var result = new EvaluacionDto
        {
            Id = evaluacion.Id,
            Titulo = evaluacion.Titulo,
            Tipo = evaluacion.Tipo,
            Ponderacion = evaluacion.Ponderacion,
            FechaEntrega = evaluacion.FechaEntrega,
            CursoId = evaluacion.CursoId
        };

        return CreatedAtAction(nameof(GetEvaluacion), new { id = evaluacion.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEvaluacion(int id, UpdateEvaluacionDto dto)
    {
        var evaluacion = await _context.Evaluaciones.FindAsync(id);

        if (evaluacion == null)
            return NotFound();

        var cursoExiste = await _context.Cursos.AnyAsync(c => c.Id == dto.CursoId);
        if (!cursoExiste)
            return BadRequest($"No existe un curso con el Id {dto.CursoId}.");

        evaluacion.Titulo = dto.Titulo;
        evaluacion.Tipo = dto.Tipo;
        evaluacion.Ponderacion = dto.Ponderacion;
        evaluacion.FechaEntrega = dto.FechaEntrega;
        evaluacion.CursoId = dto.CursoId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvaluacion(int id)
    {
        var evaluacion = await _context.Evaluaciones.FindAsync(id);

        if (evaluacion == null)
            return NotFound();

        _context.Evaluaciones.Remove(evaluacion);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
