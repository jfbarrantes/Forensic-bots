using LosPatitos.Models;

namespace LosPatitos.Service
{
    public interface IReporteMensualService
    {
        Task<List<ReporteMensualListaViewModel>> ObtenerListadoAsync();
        Task GenerarReportesAsync();
    }
}
