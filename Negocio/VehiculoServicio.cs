using AutofixMantenimiento.Datos;
using AutofixMantenimiento.Models;

namespace AutofixMantenimiento.Negocio
{
    public class VehiculoServicio
    {
        private readonly VehiculoRepositorio _repositorio;

        public VehiculoServicio(VehiculoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Vehiculo> Listar() => _repositorio.ObtenerVehiculos();

        public Vehiculo? Buscar(int id) => _repositorio.BuscarPorId(id);

        public string? Guardar(Vehiculo vehiculo)
        {
            vehiculo.Placa = (vehiculo.Placa ?? string.Empty).Trim().ToUpperInvariant();
            vehiculo.Marca = (vehiculo.Marca ?? string.Empty).Trim();
            vehiculo.Modelo = (vehiculo.Modelo ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(vehiculo.Placa))
                return "La placa es obligatoria.";

            if (_repositorio.ExistePlaca(vehiculo.Placa, vehiculo.Id))
                return "Ya existe otro vehículo registrado con esa placa.";

            if (vehiculo.Anio > DateTime.Now.Year + 1 || vehiculo.Anio < 1900)
                return "El año del vehículo debe estar entre 1900 y el próximo año.";

            if (vehiculo.Kilometraje < 0)
                return "El kilometraje no puede ser negativo.";

            if (vehiculo.Id == 0)
                _repositorio.Agregar(vehiculo);
            else if (!_repositorio.Actualizar(vehiculo))
                return "No se encontró el vehículo para actualizar.";

            return null;
        }

        public bool Eliminar(int id) => _repositorio.Eliminar(id);
    }
}
