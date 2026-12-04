using System.ComponentModel.DataAnnotations;

namespace AutofixMantenimiento.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un vehículo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un vehículo válido.")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de mantenimiento.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de mantenimiento válido.")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La hora es obligatoria.")]
        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; } = new TimeSpan(9, 0, 0);

        [Required(ErrorMessage = "El kilometraje es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo.")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }

        // Propiedades de lectura para mostrar en el listado (JOIN)
        public string? PlacaVehiculo { get; set; }
        public string? VehiculoDetalle { get; set; }
        public string? NombreTipoMantenimiento { get; set; }
    }
}
