using System.Data.SqlClient;

namespace Datos
{
    public class Conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(
                "Server=.;Database=TalentPlusDBs;Trusted_Connection=True;");
        }
    }
}
