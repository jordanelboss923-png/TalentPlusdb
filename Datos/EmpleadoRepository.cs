using System.Data.SqlClient;

namespace Datos
{
    public class EmpleadoRepository
    {
        public void Insertar(string cedula, string nombre, string apellido, string cargo, decimal salario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Empleados VALUES (@Cedula,@Nombre,@Apellido,@Cargo,@Salario,GETDATE())", cn);

                cmd.Parameters.AddWithValue("@Cedula", cedula);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@Cargo", cargo);
                cmd.Parameters.AddWithValue("@Salario", salario);

                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader Listar()
        {
            SqlConnection cn = Conexion.ObtenerConexion();
            cn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Empleados", cn);
            return cmd.ExecuteReader();
        }

        public SqlDataReader Buscar(string cedula)
        {
            SqlConnection cn = Conexion.ObtenerConexion();
            cn.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Empleados WHERE Cedula=@Cedula", cn);
            cmd.Parameters.AddWithValue("@Cedula", cedula);
            return cmd.ExecuteReader();
        }

        public void Actualizar(string cedula, string nombre, string apellido, string cargo, decimal salario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Empleados SET 
                      Nombre=@Nombre, Apellido=@Apellido, Cargo=@Cargo, Salario=@Salario
                      WHERE Cedula=@Cedula", cn);

                cmd.Parameters.AddWithValue("@Cedula", cedula);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@Cargo", cargo);
                cmd.Parameters.AddWithValue("@Salario", salario);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(string cedula)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Empleados WHERE Cedula=@Cedula", cn);
                cmd.Parameters.AddWithValue("@Cedula", cedula);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
