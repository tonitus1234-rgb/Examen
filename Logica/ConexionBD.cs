
using Microsoft.Data.SqlClient;

namespace TallerReparacionesWeb.Logica
{
    public class ConexionBD
    {
        private string cadena =
            @"Server=.\SQLEXPRESS;
              Database=TallerReparaciones;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
