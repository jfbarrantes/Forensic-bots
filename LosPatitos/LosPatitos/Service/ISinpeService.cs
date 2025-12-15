using LosPatitos.Models;

namespace LosPatitos.Service
{
    public interface ISinpeService
    {
        Task<bool> RegistrarPagoAsync(Sinpe model);
        Task<List<Sinpe>> ObtenerCajaAsync(int idCaja);
        Task<bool> SincronizarSinpeAsync(int idSinpe);
    }
}
