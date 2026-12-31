using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApp.API.Data;
using ToDoApp.API.Models;

namespace ToDoApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TareasController : ControllerBase
{
    private readonly ToDoAppDbContext _context;

    public TareasController(ToDoAppDbContext context)
    {
        _context = context;
    }

    // GET: api/tareas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> ObtenerTareas()
    {
        var tareas = await _context.Tareas
            .OrderByDescending(t => t.Id)
            .ToListAsync();

        return Ok(tareas);
    }

    // GET: api/tareas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Tarea>> ObtenerTarea(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        return Ok(tarea);
    }

    // POST: api/tareas
    [HttpPost]
    public async Task<ActionResult<Tarea>> CrearTarea(Tarea tarea)
    {
        tarea.Id = 0;
        tarea.FechaCreacion = DateTime.Now;

        _context.Tareas.Add(tarea);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerTarea),
            new { id = tarea.Id },
            tarea
        );
    }

    // PUT: api/tareas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarTarea(int id, Tarea tarea)
    {
        if (id != tarea.Id)
            return BadRequest();

        var tareaExistente = await _context.Tareas.FindAsync(id);

        if (tareaExistente == null)
            return NotFound();

        tareaExistente.Titulo = tarea.Titulo;
        tareaExistente.Descripcion = tarea.Descripcion;
        tareaExistente.FechaVencimiento = tarea.FechaVencimiento;
        tareaExistente.Completada = tarea.Completada;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/tareas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarTarea(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        _context.Tareas.Remove(tarea);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
