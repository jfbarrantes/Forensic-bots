using LosPatitos.Models;

namespace LosPatitos.Service
{
    public interface ICajaService
    {
        Task<List<Caja>> ObtenerCajasComercioAsync(int idComercio);

        Task<Caja> ObtenerIDAsync(int id);
        Task<bool> RegistrarCajaAsync(Caja model);

        Task<bool> ActualizarCajaAsync(Caja model);

        Task<bool> EliminarCajaAsync(int id);
        Task<List<SinpeListaViewModel>> ObtenerSinpesCajaAsync(int idCaja);
        Task SincronizarSinpeAsync(int idSinpe);
        Task<Caja> ObtenerTelefonoAsync(string telefono);
    }
}
