using AutofixMantenimiento.Datos;
using AutofixMantenimiento.Models;

namespace AutofixMantenimiento.Negocio
{
    public class MantenimientoServicio
    {
        private static readonly string[] EstadosPermitidos =
        {
            "Pendiente", "En Proceso", "Completado", "Cancelado"
        };

        private readonly MantenimientoRepositorio _mantenimientoRepo;
        private readonly VehiculoRepositorio _vehiculoRepo;
        private readonly TipoMantenimientoRepositorio _tipoRepo;

        public MantenimientoServicio(
            MantenimientoRepositorio mantenimientoRepo,
            VehiculoRepositorio vehiculoRepo,
            TipoMantenimientoRepositorio tipoRepo)
        {
            _mantenimientoRepo = mantenimientoRepo;
            _vehiculoRepo = vehiculoRepo;
            _tipoRepo = tipoRepo;
        }

        public List<Mantenimiento> Listar() => _mantenimientoRepo.ObtenerMantenimientos();

        public Mantenimiento? Buscar(int id) => _mantenimientoRepo.BuscarPorId(id);

        public List<Vehiculo> ObtenerVehiculosCombo() => _vehiculoRepo.ObtenerVehiculos();

        public List<TipoMantenimiento> ObtenerTiposCombo() => _tipoRepo.ObtenerTipos();

        public string? Guardar(Mantenimiento mantenimiento)
        {
            if (mantenimiento.IdVehiculo <= 0 || !_vehiculoRepo.ExisteId(mantenimiento.IdVehiculo))
                return "El vehículo seleccionado no existe en la base de datos.";

            if (mantenimiento.IdTipoMantenimiento <= 0 || !_tipoRepo.ExisteId(mantenimiento.IdTipoMantenimiento))
                return "El tipo de mantenimiento seleccionado no existe en la base de datos.";

            if (mantenimiento.Fecha == default)
                return "La fecha del mantenimiento es obligatoria.";

            if (mantenimiento.Hora < TimeSpan.Zero || mantenimiento.Hora >= TimeSpan.FromHours(24))
                return "La hora del mantenimiento no es válida.";

            if (mantenimiento.Kilometraje < 0)
                return "El kilometraje no puede ser negativo.";

            mantenimiento.Estado = (mantenimiento.Estado ?? string.Empty).Trim();
            if (!EstadosPermitidos.Contains(mantenimiento.Estado))
                return "El estado seleccionado no es válido.";

            if (mantenimiento.Id == 0)
                _mantenimientoRepo.Agregar(mantenimiento);
            else if (!_mantenimientoRepo.Actualizar(mantenimiento))
                return "No se encontró el mantenimiento para actualizar.";

            return null;
        }

        public string? CambiarEstado(int id, string nuevoEstado)
        {
            nuevoEstado = (nuevoEstado ?? string.Empty).Trim();
            if (!EstadosPermitidos.Contains(nuevoEstado))
                return "Estado no válido.";

            if (!_mantenimientoRepo.CambiarEstado(id, nuevoEstado))
                return "No se encontró el mantenimiento para actualizar su estado.";

            return null;
        }

        public bool Eliminar(int id) => _mantenimientoRepo.Eliminar(id);
    }
}
