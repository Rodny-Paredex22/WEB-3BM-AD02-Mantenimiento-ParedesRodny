using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MagnaTaller.Web.Datos.Modelos;
using MagnaTaller.Web.Negocio.Interfaces;

namespace MagnaTaller.Web.Controllers
{
    // CAPA DE PRESENTACIÓN: CONTROLADOR ORQUESTADOR LIMPIO
    public class MantenimientosController : Controller
    {
        private readonly IMantenimientoService _mantenimientoService;

        public MantenimientosController(IMantenimientoService mantenimientoService)
        {
            _mantenimientoService = mantenimientoService;
        }

        // LISTADO PRINCIPAL DE MANTENIMIENTOS (GET)
        [HttpGet]
        public IActionResult Index()
        {
            var lista = _mantenimientoService.ListarMantenimientos();
            return View(lista);
        }

        // FORMULARIO DE REGISTRO (GET)
        [HttpGet]
        public IActionResult Crear()
        {
            CargarCombos();
            return View(new Mantenimiento());
        }

        // PROCESAR REGISTRO (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Mantenimiento mantenimiento)
        {
            string error = _mantenimientoService.RegistrarMantenimiento(mantenimiento);
            if (!string.IsNullOrEmpty(error))
            {
                ViewBag.Error = error;
                CargarCombos(mantenimiento.IdVehiculo, mantenimiento.IdTipoMantenimiento);
                return View(mantenimiento);
            }

            TempData["Exito"] = "Mantenimiento registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // FORMULARIO DE EDICIÓN POR ID PRESELECCIONANDO COMBOS (GET)
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var mantenimiento = _mantenimientoService.ObtenerMantenimientoPorId(id);
            if (mantenimiento == null)
            {
                TempData["Error"] = "El mantenimiento solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            CargarCombos(mantenimiento.IdVehiculo, mantenimiento.IdTipoMantenimiento);
            return View(mantenimiento);
        }

        // PROCESAR ACTUALIZACIÓN (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Mantenimiento mantenimiento)
        {
            string error = _mantenimientoService.ActualizarMantenimiento(mantenimiento);
            if (!string.IsNullOrEmpty(error))
            {
                ViewBag.Error = error;
                CargarCombos(mantenimiento.IdVehiculo, mantenimiento.IdTipoMantenimiento);
                return View(mantenimiento);
            }

            TempData["Exito"] = "Mantenimiento actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // CAMBIAR ESTADO DESDE EL LISTADO (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string nuevoEstado)
        {
            bool ok = _mantenimientoService.CambiarEstadoMantenimiento(id, nuevoEstado);
            if (ok)
                TempData["Exito"] = $"Estado actualizado a '{nuevoEstado}'.";
            else
                TempData["Error"] = "No se pudo cambiar el estado del mantenimiento.";

            return RedirectToAction(nameof(Index));
        }

        // ELIMINAR MANTENIMIENTO TRAS CONFIRMACIÓN VISUAL (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            bool ok = _mantenimientoService.EliminarMantenimiento(id);
            if (ok)
                TempData["Exito"] = "Mantenimiento eliminado correctamente.";
            else
                TempData["Error"] = "No se pudo eliminar el mantenimiento.";

            return RedirectToAction(nameof(Index));
        }

        // POBLAR COMBOBOX DINÁMICOS DESDE SQL SERVER
        private void CargarCombos(int? idVehiculoSeleccionado = null, int? idTipoSeleccionado = null)
        {
            ViewBag.Vehiculos = new SelectList(
                _mantenimientoService.ObtenerVehiculosCombo(),
                "Id",
                "DescripcionCombo",
                idVehiculoSeleccionado);

            ViewBag.TiposMantenimiento = new SelectList(
                _mantenimientoService.ObtenerTiposMantenimientoCombo(),
                "Id",
                "Nombre",
                idTipoSeleccionado);
        }
    }
}
