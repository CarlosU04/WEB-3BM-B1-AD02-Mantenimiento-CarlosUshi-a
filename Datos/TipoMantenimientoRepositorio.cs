using Microsoft.Data.SqlClient;
using System.Data;
using AutofixMantenimiento.Models;

namespace AutofixMantenimiento.Datos
{
    public class TipoMantenimientoRepositorio
    {
        private readonly string _cadenaConexion;

        public TipoMantenimientoRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("AutofixConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'AutofixConnection'.");
        }

        private SqlConnection CrearConexion() => new(_cadenaConexion);

        public List<TipoMantenimiento> ObtenerTipos()
        {
            var tipos = new List<TipoMantenimiento>();
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento ORDER BY Nombre",
                conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                tipos.Add(new TipoMantenimiento
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                });
            }
            return tipos;
        }

        public bool ExisteId(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.TiposMantenimiento WHERE Id = @Id",
                conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
    }
}
