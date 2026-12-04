using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using AutoTechMantenimientos3Capas.Models;
using AutoTechMantenimientos3Capas.Negocio;

namespace AutoTechMantenimientos3Capas.Controllers
{
    public class MantenimientoController : Controller
    {
        private readonly MantenimientoServicio _servicio;

        public MantenimientoController(MantenimientoServicio servicio)
        {
            _servicio = servicio;
        }

        // Cargar los combobox y el listado
        private void CargarDatos()
        {
            ViewBag.Vehiculos = new SelectList(
                _servicio.ListarVehiculos(), "Id", "Placa");

            ViewBag.Tipos = new SelectList(
                _servicio.ListarTipos(), "Id", "Nombre");

            ViewBag.Lista = _servicio.Listar();
        }

        public IActionResult Index(int? idEditar)
        {
            CargarDatos();

            if (idEditar.HasValue)
            {
                var mantenimiento = _servicio.Buscar(idEditar.Value);

                if (mantenimiento != null)
                {
                    return View(mantenimiento);
                }

                TempData["Error"] = "Mantenimiento no encontrado";
            }

            return View(new Mantenimiento
            {
                Fecha = DateTime.Today,
                Estado = "Pendiente"
            });
        }

        // Registrar o modificar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(Mantenimiento mantenimiento)
        {
            if (!ModelState.IsValid)
            {
                CargarDatos();
                return View("Index", mantenimiento);
            }

            try
            {
                bool resultado = _servicio.Guardar(mantenimiento);

                if (resultado)
                {
                    TempData["Mensaje"] = mantenimiento.Id == 0
                        ? "Mantenimiento registrado correctamente"
                        : "Mantenimiento modificado correctamente";

                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "No se pudo guardar");
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Error al guardar en la base de datos");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            CargarDatos();

            return View("Index", mantenimiento);
        }

        // Eliminar mantenimiento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                if (_servicio.Eliminar(id))
                {
                    TempData["Mensaje"] = "Mantenimiento eliminado correctamente";
                }
                else
                {
                    TempData["Error"] = "No se encontro el mantenimiento";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo eliminar el mantenimiento";
            }

            return RedirectToAction("Index");
        }
    }
}