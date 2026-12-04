using MagnaTaller.Web.Datos.Modelos;
using MagnaTaller.Web.Datos.Repositorios;
using MagnaTaller.Web.Negocio.Interfaces;

namespace MagnaTaller.Web.Negocio.Servicios
{
    // CAPA DE NEGOCIO: VALIDACIONES EN SERVIDOR Y COORDINACIÓN CON REPOSITORIOS
    public class MantenimientoService : IMantenimientoService
    {
        private readonly MantenimientoRepositorio _mantenimientoRepo;
        private readonly CatalogoRepositorio _catalogoRepo;

        private static readonly string[] EstadosValidos =
        {
            "Pendiente", "En revisión", "En proceso", "Finalizado", "Cancelado"
        };

        public MantenimientoService(
            MantenimientoRepositorio mantenimientoRepo,
            CatalogoRepositorio catalogoRepo)
        {
            _mantenimientoRepo = mantenimientoRepo;
            _catalogoRepo = catalogoRepo;
        }

        public List<Mantenimiento> ListarMantenimientos()
        {
            return _mantenimientoRepo.Listar();
        }

        public Mantenimiento? ObtenerMantenimientoPorId(int id)
        {
            if (id <= 0) return null;
            return _mantenimientoRepo.ObtenerPorId(id);
        }

        public string RegistrarMantenimiento(Mantenimiento mantenimiento)
        {
            string error = Validar(mantenimiento, esEdicion: false);
            if (!string.IsNullOrEmpty(error)) return error;

            bool guardado = _mantenimientoRepo.Crear(mantenimiento);
            return guardado ? string.Empty : "No se pudo guardar el mantenimiento en SQL Server.";
        }

        public string ActualizarMantenimiento(Mantenimiento mantenimiento)
        {
            string error = Validar(mantenimiento, esEdicion: true);
            if (!string.IsNullOrEmpty(error)) return error;

            bool actualizado = _mantenimientoRepo.Actualizar(mantenimiento);
            return actualizado ? string.Empty : "No se pudo actualizar el mantenimiento seleccionado.";
        }

        public bool CambiarEstadoMantenimiento(int id, string nuevoEstado)
        {
            if (id <= 0 || !EstadosValidos.Contains(nuevoEstado)) return false;
            return _mantenimientoRepo.CambiarEstado(id, nuevoEstado);
        }

        public bool EliminarMantenimiento(int id)
        {
            if (id <= 0) return false;
            return _mantenimientoRepo.Eliminar(id);
        }

        public List<Vehiculo> ObtenerVehiculosCombo()
        {
            return _catalogoRepo.ObtenerVehiculos();
        }

        public List<TipoMantenimiento> ObtenerTiposMantenimientoCombo()
        {
            return _catalogoRepo.ObtenerTiposMantenimiento();
        }

        // VALIDACIONES DE CAMPOS OBLIGATORIOS, RANGOS Y LLAVES FORÁNEAS
        private string Validar(Mantenimiento m, bool esEdicion)
        {
            if (esEdicion && m.Id <= 0)
                return "El identificador del mantenimiento no es válido.";

            if (m.IdVehiculo <= 0)
                return "Debe seleccionar un vehículo válido.";

            if (m.IdTipoMantenimiento <= 0)
                return "Debe seleccionar un tipo de mantenimiento válido.";

            if (m.Fecha == default)
                return "La fecha del mantenimiento es obligatoria.";

            if (m.Hora < TimeSpan.Zero || m.Hora >= TimeSpan.FromHours(24))
                return "La hora ingresada no es válida.";

            if (m.Kilometraje < 0)
                return "El kilometraje no puede ser negativo.";

            if (string.IsNullOrWhiteSpace(m.Estado) || !EstadosValidos.Contains(m.Estado))
                return "Debe seleccionar un estado válido.";

            // VERIFICACIÓN BOOLEANA DE EXISTENCIA DE FKs EN BASE DE DATOS
            if (!_catalogoRepo.ExisteVehiculo(m.IdVehiculo))
                return "El vehículo seleccionado no existe en la base de datos.";

            if (!_catalogoRepo.ExisteTipoMantenimiento(m.IdTipoMantenimiento))
                return "El tipo de mantenimiento seleccionado no existe en la base de datos.";

            return string.Empty;
        }
    }
}
