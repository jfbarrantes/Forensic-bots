using LosPatitos.Models;
using System.Threading.Tasks;

namespace LosPatitos.Service
{
    public interface IBitacoraService
    {
        Task RegistrarEventoAsync(BitacoraEvento evento);
        Task<List<BitacoraEvento>> ObtenerEventosAsync();
    }
}
