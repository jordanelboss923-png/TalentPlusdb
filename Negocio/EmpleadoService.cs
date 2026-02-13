using Datos;
using System.Data.SqlClient;

namespace Negocio
{
    public class EmpleadoService
    {
        EmpleadoRepository repo = new EmpleadoRepository();

        public void Registrar(string c, string n, string a, string cargo, decimal s)
            => repo.Insertar(c, n, a, cargo, s);

        public SqlDataReader Listar() => repo.Listar();
        public SqlDataReader Buscar(string cedula) => repo.Buscar(cedula);
        public void Actualizar(string c, string n, string a, string cargo, decimal s)
            => repo.Actualizar(c, n, a, cargo, s);
        public void Eliminar(string cedula) => repo.Eliminar(cedula);
    }
}
