using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApplicationExam4.Data;
using TodoApplicationExam4.Models;

namespace TodoApplicationExam4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly TodoDbContext _db;
    public TodosController(TodoDbContext db) { _db = db; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Todo>>> GetAll()
        => await _db.Todos.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Todo>> GetById(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null) return NotFound();
        return todo;
    }

    [HttpPost]
    public async Task<ActionResult<Todo>> Create(Todo input)
    {
        _db.Todos.Add(input);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Todo update)
    {
        var todo = await _db.Todos.FirstOrDefaultAsync(t => t.Id == id);
        if (todo is null) return NotFound();
        if (!string.IsNullOrWhiteSpace(update.Title)) todo.Title = update.Title.Trim();
        todo.Description = update.Description;
        todo.IsDone = update.IsDone;
        todo.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(todo);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null) return NotFound();
        _db.Todos.Remove(todo);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
