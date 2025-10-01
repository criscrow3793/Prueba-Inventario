using Microsoft.AspNetCore.Mvc;
using TransaccionesService.Dto;

namespace TransaccionesService.Repository
{
    public interface ITransaccionesRepository
    {
         Task<IEnumerable<TransaccionDto>> GetAll();
        Task<TransaccionDto> GetById(int id);
        Task Crear(Transaccion transaccion);
    }
}
