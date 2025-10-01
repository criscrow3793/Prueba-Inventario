using CategoriasService.Dto;
using Microsoft.AspNetCore.Mvc;

namespace CategoriasService.Repository
{
    public interface ICategoriasRepository
    {
        Task<IEnumerable<CategoriaDto>> GetAll();
        Task<CategoriaDto> GetById(int id);

    }
}
