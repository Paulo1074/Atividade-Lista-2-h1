using ProjetoCursos.DTO;
using ProjetoCursos.Models;

namespace ProjetoCursos.Services
{
    public interface ICursoService
    {
        Task<List<Curso>> GetAll();
        Task<Curso> GetById(int id);
        Task<Curso> Create(CursoDTO dto);
        Task<Curso> Update(int id, CursoDTO dto);
        Task<bool> Delete(int id);
    }
}