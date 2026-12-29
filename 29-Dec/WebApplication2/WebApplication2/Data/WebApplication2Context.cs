using Microsoft.EntityFrameworkCore;

public class WebApplication2Context(DbContextOptions<WebApplication2Context> options) : DbContext(options)
{
    public DbSet<WebApplication2.Models.Employee> Employee { get; set; } = default!;
}
