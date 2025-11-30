using Microsoft.EntityFrameworkCore;
using ProjetoCursos.Data;
using ProjetoCursos.DTO;
using ProjetoCursos.Models;

namespace ProjetoCursos.Services
{
    public class CursoService : ICursoService
    {
        private readonly AppDbContext _db;

        public CursoService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Curso>> GetAll() => await _db.Cursos.ToListAsync();

        public async Task<Curso> GetById(int id) => await _db.Cursos.FindAsync(id);

        public async Task<Curso> Create(CursoDTO dto)
        {
            var curso = new Curso { Nome = dto.Nome, CargaHoraria = dto.CargaHoraria };
            _db.Cursos.Add(curso);
            await _db.SaveChangesAsync();
            return curso;
        }

        public async Task<Curso> Update(int id, CursoDTO dto)
        {
            var curso = await _db.Cursos.FindAsync(id);
            if (curso == null) return null;

            curso.Nome = dto.Nome;
            curso.CargaHoraria = dto.CargaHoraria;
            await _db.SaveChangesAsync();
            return curso;
        }

        public async Task<bool> Delete(int id)
        {
            var curso = await _db.Cursos.FindAsync(id);
            if (curso == null) return false;

            _db.Cursos.Remove(curso);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}