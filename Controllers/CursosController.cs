using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorEvaluaciones.Api.Data;
using GestorEvaluaciones.Api.DTOs;
using GestorEvaluaciones.Api.Models;

namespace GestorEvaluaciones.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CursosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CursosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CursoDto>>> GetCursos()
    {
        var cursos = await _context.Cursos
            .Select(c => new CursoDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Codigo = c.Codigo,
                Creditos = c.Creditos
            })
            .ToListAsync();

        return Ok(cursos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CursoDto>> GetCurso(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);

        if (curso == null)
            return NotFound();

        var dto = new CursoDto
        {
            Id = curso.Id,
            Nombre = curso.Nombre,
            Codigo = curso.Codigo,
            Creditos = curso.Creditos
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<CursoDto>> CreateCurso(CreateCursoDto dto)
    {
        var curso = new Curso
        {
            Nombre = dto.Nombre,
            Codigo = dto.Codigo,
            Creditos = dto.Creditos
        };

        _context.Cursos.Add(curso);
        await _context.SaveChangesAsync();

        var result = new CursoDto
        {
            Id = curso.Id,
            Nombre = curso.Nombre,
            Codigo = curso.Codigo,
            Creditos = curso.Creditos
        };

        return CreatedAtAction(nameof(GetCurso), new { id = curso.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCurso(int id, UpdateCursoDto dto)
    {
        var curso = await _context.Cursos.FindAsync(id);

        if (curso == null)
            return NotFound();

        curso.Nombre = dto.Nombre;
        curso.Codigo = dto.Codigo;
        curso.Creditos = dto.Creditos;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCurso(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);

        if (curso == null)
            return NotFound();

        _context.Cursos.Remove(curso);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
