using Microsoft.EntityFrameworkCore;
using sistema_tarefas_api.Models;


namespace sistema_tarefas_api.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {}

        public DbSet<Tarefa> Tarefas { get; set; }
    }
}
