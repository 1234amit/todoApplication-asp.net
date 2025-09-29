using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TodoApplicationExam4.Models;

namespace TodoApplicationExam4.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }
    public DbSet<Todo> Todos => Set<Todo>();
}
