using Microsoft.Data.SqlClient;
using System.Data;
using AutofixMantenimiento.Models;

namespace AutofixMantenimiento.Datos
{
    public class MantenimientoRepositorio
    {
        private readonly string _cadenaConexion;

        public MantenimientoRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("AutofixConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'AutofixConnection'.");
        }

        private SqlConnection CrearConexion() => new(_cadenaConexion);

        private static Mantenimiento LeerMantenimiento(SqlDataReader lector) => new()
        {
            Id = lector.GetInt32(0),
            IdVehiculo = lector.GetInt32(1),
            IdTipoMantenimiento = lector.GetInt32(2),
            Fecha = lector.GetDateTime(3),
            Hora = lector.GetTimeSpan(4),
            Kilometraje = lector.GetInt32(5),
            Estado = lector.GetString(6),
            Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7),
            PlacaVehiculo = lector.GetString(8),
            VehiculoDetalle = lector.GetString(9),
            NombreTipoMantenimiento = lector.GetString(10)
        };

        private static void AgregarParametros(SqlCommand command, Mantenimiento mantenimiento)
        {
            command.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = mantenimiento.IdVehiculo;
            command.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = mantenimiento.IdTipoMantenimiento;
            command.Parameters.Add("@Fecha", SqlDbType.Date).Value = mantenimiento.Fecha.Date;
            command.Parameters.Add("@Hora", SqlDbType.Time).Value = mantenimiento.Hora;
            command.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = mantenimiento.Kilometraje;
            command.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = mantenimiento.Estado;
            command.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(mantenimiento.Observaciones) ? DBNull.Value : mantenimiento.Observaciones.Trim();
        }

        public List<Mantenimiento> ObtenerMantenimientos()
        {
            var lista = new List<Mantenimiento>();
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                @"SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora, m.Kilometraje, m.Estado, m.Observaciones,
                         v.Placa, CONCAT(v.Marca, ' ', v.Modelo, ' (', v.Anio, ')') AS VehiculoDetalle,
                         t.Nombre AS NombreTipoMantenimiento
                  FROM dbo.Mantenimientos m
                  INNER JOIN dbo.Vehiculos v ON m.IdVehiculo = v.Id
                  INNER JOIN dbo.TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                  ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC",
                conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                lista.Add(LeerMantenimiento(lector));
            return lista;
        }

        public Mantenimiento? BuscarPorId(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                @"SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora, m.Kilometraje, m.Estado, m.Observaciones,
                         v.Placa, CONCAT(v.Marca, ' ', v.Modelo, ' (', v.Anio, ')') AS VehiculoDetalle,
                         t.Nombre AS NombreTipoMantenimiento
                  FROM dbo.Mantenimientos m
                  INNER JOIN dbo.Vehiculos v ON m.IdVehiculo = v.Id
                  INNER JOIN dbo.TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                  WHERE m.Id = @Id",
                conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerMantenimiento(lector) : null;
        }

        public int Agregar(Mantenimiento mantenimiento)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                @"INSERT INTO dbo.Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                  OUTPUT INSERTED.Id
                  VALUES (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones)",
                conexion);
            AgregarParametros(comando, mantenimiento);
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public bool Actualizar(Mantenimiento mantenimiento)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                @"UPDATE dbo.Mantenimientos
                  SET IdVehiculo = @IdVehiculo,
                      IdTipoMantenimiento = @IdTipoMantenimiento,
                      Fecha = @Fecha,
                      Hora = @Hora,
                      Kilometraje = @Kilometraje,
                      Estado = @Estado,
                      Observaciones = @Observaciones
                  WHERE Id = @Id",
                conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = mantenimiento.Id;
            AgregarParametros(comando, mantenimiento);
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool CambiarEstado(int id, string nuevoEstado)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id",
                conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = nuevoEstado;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "DELETE FROM dbo.Mantenimientos WHERE Id = @Id",
                conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }
    }
}
