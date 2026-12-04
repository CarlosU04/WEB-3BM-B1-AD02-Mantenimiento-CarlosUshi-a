using AutofixMantenimiento.Models;
using AutofixMantenimiento.Negocio;
using Microsoft.AspNetCore.Mvc;

namespace AutofixMantenimiento.Controllers
{
    public class MantenimientoController : Controller
    {
        private readonly MantenimientoServicio _servicio;

        public MantenimientoController(MantenimientoServicio servicio)
        {
            _servicio = servicio;
        }

        private void CargarCatalogos()
        {
            ViewBag.Vehiculos = _servicio.ObtenerVehiculosCombo();
            ViewBag.TiposMantenimiento = _servicio.ObtenerTiposCombo();
            ViewBag.Lista = _servicio.Listar();
        }

        [HttpGet]
        public IActionResult Index(int? idEditar)
        {
            CargarCatalogos();

            if (idEditar.HasValue)
            {
                var encontrado = _servicio.Buscar(idEditar.Value);
                if (encontrado is null)
                {
                    TempData["Error"] = "No se encontró el mantenimiento solicitado.";
                    return RedirectToAction(nameof(Index));
                }
                return View(encontrado);
            }

            return View(new Mantenimiento
            {
                Fecha = DateTime.Today,
                Hora = new TimeSpan(9, 0, 0),
                Estado = "Pendiente"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(Mantenimiento mantenimiento)
        {
            if (ModelState.IsValid)
            {
                string? error = _servicio.Guardar(mantenimiento);
                if (error is null)
                {
                    TempData["Mensaje"] = mantenimiento.Id == 0
                        ? "Mantenimiento registrado correctamente."
                        : "Mantenimiento actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }

            CargarCatalogos();
            return View("Index", mantenimiento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            string? error = _servicio.CambiarEstado(id, estado);
            if (error is null)
                TempData["Mensaje"] = $"Estado actualizado a '{estado}'.";
            else
                TempData["Error"] = error;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            bool eliminado = _servicio.Eliminar(id);
            if (eliminado)
                TempData["Mensaje"] = "Mantenimiento eliminado correctamente.";
            else
                TempData["Error"] = "No se encontró el mantenimiento para eliminar.";

            return RedirectToAction(nameof(Index));
        }
    }
}
