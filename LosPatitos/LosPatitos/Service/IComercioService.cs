using LosPatitos.Models;


namespace LosPatitos.Service
{
    public interface IComercioService
    {
        Task<List<Comercio>> ObtenerTodoAsync();
        Task<bool> RegistrarComercioAsync(Comercio model);

        Task<bool> ActualizarComercioAsync(ComercioEditViewModel model);
        Task<ComercioEditViewModel> ObtenerIDAsync(int id);

        Task<Comercio> ObtenerDetallesAsync(int id);


    }
}
