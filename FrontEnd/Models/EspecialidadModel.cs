using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FrontEnd.Models
{
    public class EspecialidadModel
    {
        [Required(ErrorMessage = "Debe seleccionar una especialidad")]
        [Display(Name = "Especialidad")]
        public int IdEspecialidad { get; set; }

        public IEnumerable<SelectListItem>? ListaEspecialidades { get; set; }
    }
}
