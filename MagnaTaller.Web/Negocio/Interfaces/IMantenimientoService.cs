using MagnaTaller.Web.Datos.Modelos;

namespace MagnaTaller.Web.Negocio.Interfaces
{
    // CONTRATO DE LA CAPA DE NEGOCIO PARA MANTENIMIENTOS
    public interface IMantenimientoService
    {
        List<Mantenimiento> ListarMantenimientos();
        Mantenimiento? ObtenerMantenimientoPorId(int id);
        string RegistrarMantenimiento(Mantenimiento mantenimiento);
        string ActualizarMantenimiento(Mantenimiento mantenimiento);
        bool CambiarEstadoMantenimiento(int id, string nuevoEstado);
        bool EliminarMantenimiento(int id);
        List<Vehiculo> ObtenerVehiculosCombo();
        List<TipoMantenimiento> ObtenerTiposMantenimientoCombo();
    }
}
