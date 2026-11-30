using BusinessLogicLevel.Servicios;
using FrontEnd.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.NetworkInformation;
using static QuestPDF.Helpers.Colors;

namespace FrontEnd.Controllers
{
    [Authorize]
    public class HomeController(ProfesorServicio profesorServicio, HistorialCodigoServicio historialCodigoServicio, EspecialidadServicio especialidadServicio) : Controller
    {
        private readonly ProfesorServicio _profesorServicio = profesorServicio;
        private readonly HistorialCodigoServicio _historialCodigoServicio = historialCodigoServicio;
        private readonly EspecialidadServicio _especialidadServicio = especialidadServicio;

        public async Task<IActionResult> Index()
        {
            var model = new EspecialidadModel
            {
                ListaEspecialidades = await ObtenerEspecialidades()
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerEspecialidades()
        {
            var respuestaEspecialidades = await _especialidadServicio.GetAllEspecialidadesAsync();

            if(respuestaEspecialidades.Data != null && respuestaEspecialidades.Ok == true)
            {
                return respuestaEspecialidades.Data.Select(e => new SelectListItem
                {
                    Value = e.IdEspecialidad.ToString(),
                    Text = e.NombreEspecialidad
                });
            }
            return [];

        }
        [HttpGet]
        public async Task<IActionResult> ObtenerInfoProfesor(string codigo)
        {
            var respuesta = await _profesorServicio.ObtenerProfesorInfo(codigo);

            return Json(respuesta);
            
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerHistorialCodigos()
        {
            var respuesta = await _historialCodigoServicio.ObtenerHistorialCodigos();
            return Json(respuesta);
        }

    }
}
