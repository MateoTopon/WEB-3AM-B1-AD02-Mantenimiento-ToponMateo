using System.ComponentModel.DataAnnotations;

namespace AutoTechMantenimientos3Capas.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehiculo")]
        public int IdVehiculo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un mantenimiento")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "Ingrese la fecha")]
        [DataType(DataType.Date)]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Ingrese la hora")]
        [DataType(DataType.Time)]
        public TimeSpan? Hora { get; set; }

        [Required(ErrorMessage = "Ingrese el kilometraje")]
        [Range(0, int.MaxValue, ErrorMessage = "Kilometraje incorrecto")]
        public int? Kilometraje { get; set; }

        [Required(ErrorMessage = "Seleccione el estado")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(250, ErrorMessage = "Maximo 250 caracteres")]
        public string? Observaciones { get; set; }

        // Datos para mostrar en el listado
        public string? Placa { get; set; }
        public string? NombreMantenimiento { get; set; }
    }
}