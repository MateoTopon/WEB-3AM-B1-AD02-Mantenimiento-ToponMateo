using Microsoft.Data.SqlClient;

namespace AutoTechMantenimientos3Capas.Datos
{
    public class Conexion
    {
        private readonly string _cadenaConexion;

        public Conexion(IConfiguration configuration)
        {
            _cadenaConexion = configuration
                .GetConnectionString("AutoTechConnection")
                ?? throw new InvalidOperationException("No se encontro la conexion");
        }

        public SqlConnection CrearConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}