using Microsoft.Data.SqlClient;
using System.Data;
using AutoTechMantenimientos3Capas.Models;

namespace AutoTechMantenimientos3Capas.Datos
{
    public class MantenimientoRepositorio
    {
        private readonly Conexion _conexion;

        public MantenimientoRepositorio(Conexion conexion)
        {
            _conexion = conexion;
        }

        // Listar los vehiculos para el combobox
        public List<Vehiculo> ListarVehiculos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using var conexion = _conexion.CrearConexion();

            string sql = "SELECT * FROM Vehiculos ORDER BY Placa";

            using var comando = new SqlCommand(sql, conexion);

            conexion.Open();

            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = lector.GetInt32(0),
                    Placa = lector.GetString(1),
                    Marca = lector.GetString(2),
                    Modelo = lector.GetString(3),
                    Anio = lector.GetInt32(4),
                    Kilometraje = lector.GetInt32(5)
                });
            }

            return lista;
        }

        // Listar los tipos de mantenimiento
        public List<TipoMantenimiento> ListarTipos()
        {
            List<TipoMantenimiento> lista = new List<TipoMantenimiento>();

            using var conexion = _conexion.CrearConexion();

            string sql = "SELECT * FROM TiposMantenimiento ORDER BY Nombre";

            using var comando = new SqlCommand(sql, conexion);

            conexion.Open();

            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Descripcion = lector.IsDBNull(2) ? "" : lector.GetString(2)
                });
            }

            return lista;
        }

        // Leer los datos de un mantenimiento
        private Mantenimiento LeerMantenimiento(SqlDataReader lector)
        {
            return new Mantenimiento
            {
                Id = lector.GetInt32(0),
                IdVehiculo = lector.GetInt32(1),
                IdTipoMantenimiento = lector.GetInt32(2),
                Fecha = lector.GetDateTime(3),
                Hora = lector.GetTimeSpan(4),
                Kilometraje = lector.GetInt32(5),
                Estado = lector.GetString(6),
                Observaciones = lector.IsDBNull(7) ? "" : lector.GetString(7),
                Placa = lector.GetString(8),
                NombreMantenimiento = lector.GetString(9)
            };
        }

        // Listar todos los mantenimientos
        public List<Mantenimiento> Listar()
        {
            List<Mantenimiento> lista = new List<Mantenimiento>();

            using var conexion = _conexion.CrearConexion();

            string sql = @"SELECT M.Id, M.IdVehiculo,
                           M.IdTipoMantenimiento, M.Fecha,
                           M.Hora, M.Kilometraje, M.Estado,
                           M.Observaciones, V.Placa, T.Nombre
                           FROM Mantenimientos M
                           INNER JOIN Vehiculos V
                           ON M.IdVehiculo = V.Id
                           INNER JOIN TiposMantenimiento T
                           ON M.IdTipoMantenimiento = T.Id
                           ORDER BY M.Id DESC";

            using var comando = new SqlCommand(sql, conexion);

            conexion.Open();

            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(LeerMantenimiento(lector));
            }

            return lista;
        }

        // Buscar un mantenimiento por su Id
        public Mantenimiento? Buscar(int id)
        {
            using var conexion = _conexion.CrearConexion();

            string sql = @"SELECT M.Id, M.IdVehiculo,
                           M.IdTipoMantenimiento, M.Fecha,
                           M.Hora, M.Kilometraje, M.Estado,
                           M.Observaciones, V.Placa, T.Nombre
                           FROM Mantenimientos M
                           INNER JOIN Vehiculos V
                           ON M.IdVehiculo = V.Id
                           INNER JOIN TiposMantenimiento T
                           ON M.IdTipoMantenimiento = T.Id
                           WHERE M.Id = @Id";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Id", id);

            conexion.Open();

            using var lector = comando.ExecuteReader();

            if (lector.Read())
            {
                return LeerMantenimiento(lector);
            }

            return null;
        }

        // Parametros utilizados para registrar y modificar
        private void AgregarParametros(SqlCommand comando, Mantenimiento mantenimiento)
        {
            comando.Parameters.AddWithValue("@IdVehiculo",
                mantenimiento.IdVehiculo);

            comando.Parameters.AddWithValue("@IdTipoMantenimiento",
                mantenimiento.IdTipoMantenimiento);

            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value =
                mantenimiento.Fecha ?? throw new Exception("Ingrese la fecha");

            comando.Parameters.Add("@Hora", SqlDbType.Time).Value =
                mantenimiento.Hora ?? throw new Exception("Ingrese la hora");

            comando.Parameters.AddWithValue("@Kilometraje",
                mantenimiento.Kilometraje ?? throw new Exception("Ingrese el kilometraje"));

            comando.Parameters.AddWithValue("@Estado",
                mantenimiento.Estado);

            comando.Parameters.Add("@Observaciones", SqlDbType.VarChar, 250).Value =
                (object?)mantenimiento.Observaciones ?? DBNull.Value;
        }

        // Registrar mantenimiento
        public bool Registrar(Mantenimiento mantenimiento)
        {
            using var conexion = _conexion.CrearConexion();

            string sql = @"INSERT INTO Mantenimientos
                           (IdVehiculo, IdTipoMantenimiento, Fecha,
                           Hora, Kilometraje, Estado, Observaciones)
                           VALUES
                           (@IdVehiculo, @IdTipoMantenimiento, @Fecha,
                           @Hora, @Kilometraje, @Estado, @Observaciones)";

            using var comando = new SqlCommand(sql, conexion);

            AgregarParametros(comando, mantenimiento);

            conexion.Open();

            return comando.ExecuteNonQuery() > 0;
        }

        // Modificar mantenimiento
        public bool Modificar(Mantenimiento mantenimiento)
        {
            using var conexion = _conexion.CrearConexion();

            string sql = @"UPDATE Mantenimientos SET
                           IdVehiculo = @IdVehiculo,
                           IdTipoMantenimiento = @IdTipoMantenimiento,
                           Fecha = @Fecha,
                           Hora = @Hora,
                           Kilometraje = @Kilometraje,
                           Estado = @Estado,
                           Observaciones = @Observaciones
                           WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexion);

            AgregarParametros(comando, mantenimiento);

            comando.Parameters.AddWithValue("@Id", mantenimiento.Id);

            conexion.Open();

            return comando.ExecuteNonQuery() > 0;
        }

        // Eliminar mantenimiento
        public bool Eliminar(int id)
        {
            using var conexion = _conexion.CrearConexion();

            string sql = "DELETE FROM Mantenimientos WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Id", id);

            conexion.Open();

            return comando.ExecuteNonQuery() > 0;
        }
    }
}