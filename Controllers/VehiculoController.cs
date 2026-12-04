using AutofixMantenimiento.Models;
using AutofixMantenimiento.Negocio;
using Microsoft.AspNetCore.Mvc;

namespace AutofixMantenimiento.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly VehiculoServicio _servicio;

        public VehiculoController(VehiculoServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public IActionResult Index(int? idEditar)
        {
            ViewBag.Lista = _servicio.Listar();

            if (idEditar.HasValue)
            {
                var encontrado = _servicio.Buscar(idEditar.Value);
                if (encontrado is null)
                {
                    TempData["Error"] = "No se encontró el vehículo solicitado.";
                    return RedirectToAction(nameof(Index));
                }
                return View(encontrado);
            }

            return View(new Vehiculo { Anio = DateTime.Now.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                string? error = _servicio.Guardar(vehiculo);
                if (error is null)
                {
                    TempData["Mensaje"] = "Vehículo guardado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }

            ViewBag.Lista = _servicio.Listar();
            return View("Index", vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                bool eliminado = _servicio.Eliminar(id);
                if (eliminado)
                    TempData["Mensaje"] = "Vehículo eliminado correctamente.";
                else
                    TempData["Error"] = "No se encontró el vehículo para eliminar.";
            }
            catch
            {
                TempData["Error"] = "No se puede eliminar el vehículo porque tiene mantenimientos asociados.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
