using Microsoft.EntityFrameworkCore;
using ProjetoCursos.Models;

namespace ProjetoCursos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) {}

        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
    }
}