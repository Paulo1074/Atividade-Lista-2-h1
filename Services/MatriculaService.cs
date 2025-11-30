using Microsoft.EntityFrameworkCore;
using ProjetoCursos.Data;
using ProjetoCursos.DTO;
using ProjetoCursos.Models;

namespace ProjetoCursos.Services
{
    public class MatriculaService : IMatriculaService
    {
        private readonly AppDbContext _db;

        public MatriculaService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Matricula>> GetAll() => await _db.Matriculas.ToListAsync();

        public async Task<Matricula> GetById(int id) => await _db.Matriculas.FindAsync(id);

        public async Task<Matricula> Create(MatriculaDTO dto)
        {
            var m = new Matricula {
                AlunoId = dto.AlunoId,
                CursoId = dto.CursoId,
                Data = dto.Data
            };

            _db.Matriculas.Add(m);
            await _db.SaveChangesAsync();
            return m;
        }

        public async Task<Matricula> Update(int id, MatriculaDTO dto)
        {
            var m = await _db.Matriculas.FindAsync(id);
            if (m == null) return null;

            m.AlunoId = dto.AlunoId;
            m.CursoId = dto.CursoId;
            m.Data = dto.Data;

            await _db.SaveChangesAsync();
            return m;
        }

        public async Task<bool> Delete(int id)
        {
            var m = await _db.Matriculas.FindAsync(id);
            if (m == null) return false;

            _db.Matriculas.Remove(m);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}