using Negocio;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Form1 : Form
    {
        EmpleadoService servicio = new EmpleadoService();

        public Form1()
        {
            InitializeComponent();
        }


        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            servicio.Registrar(
                txtCedula.Text,
                txtNombre.Text,
                txtApellido.Text,
                txtCargo.Text,
                decimal.Parse(txtSalario.Text));

            MessageBox.Show("Empleado registrado");
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvEmpleados.Rows.Clear();
            SqlDataReader dr = servicio.Listar();

            while (dr.Read())
            {
                dgvEmpleados.Rows.Add(
                    dr["Cedula"], dr["Nombre"], dr["Apellido"],
                    dr["Cargo"], dr["Salario"]);
            }
            dr.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            servicio.Eliminar(txtCedula.Text);
            MessageBox.Show("Empleado eliminado");
        }
    }
}
