using ApiCapacitacion.Dtos;
using ApiCapacitacion.Models;

namespace ApiCapacitacion.Interfaces
{
    public interface ICursoRepository
    {
        Task<List<Curso>>  GetCursos();
        Curso GetCursoById(int id);
        Curso CreateCurso(CreateCursoDtb dtb);
        Curso UpdateCurso(UpdateCursoDto dto);
    }
}
