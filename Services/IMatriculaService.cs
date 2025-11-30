using ProjetoCursos.DTO;
using ProjetoCursos.Models;

namespace ProjetoCursos.Services
{
    public interface IMatriculaService
    {
        Task<List<Matricula>> GetAll();
        Task<Matricula> GetById(int id);
        Task<Matricula> Create(MatriculaDTO dto);
        Task<Matricula> Update(int id, MatriculaDTO dto);
        Task<bool> Delete(int id);
    }
}