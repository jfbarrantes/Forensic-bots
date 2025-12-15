using LosPatitos.Models;

namespace LosPatitos.Service
{
    public interface IConfiguracionComercioService
    {
        Task<List<ConfiguracionComercioListaViewModel>> ObtenerListadoAsync();
        Task<bool> ExisteConfiguracionAsync(int idComercio);
        Task<bool> RegistrarAsync(ConfiguracionComercioCreateViewModel model);
        Task<ConfiguracionComercioEditViewModel> ObtenerIDAsync(int id);
        Task<bool> ActualizarAsync(ConfiguracionComercioEditViewModel model);
        Task<ConfiguracionComercio?> ObtenerComercioAsync(int idComercio);
    }
}
