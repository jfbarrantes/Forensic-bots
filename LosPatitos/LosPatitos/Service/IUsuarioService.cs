using LosPatitos.Models;

namespace LosPatitos.Service
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> ListarAsync();
        Task<bool> ExisteIdentificacionAsync(string identificacion);
        Task CrearAsync(Usuario usuario);
        Task<Usuario> ObtenerIDAsync(int id);
        Task EditarAsync(Usuario usuario);
    }
}
