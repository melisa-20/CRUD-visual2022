using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_MELI2
{
    public partial class frmAlumnos : Form
    {
        string conexion = "Server=AP2-PC06\\SQLEXPRESS;Database=ColegioDB;Integrated Security=True;TrustServerCertificate=True;";
        DataTable dtAlumnos = new DataTable();
        private int alumnoSeleccionadoID = -1;

        public frmAlumnos()
        {
            InitializeComponent();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            CargarDatos();
            ControlarBotones(true, false, false, true, false);
        }
        private void ControlarBotones(bool nuevo, bool guardar, bool actualizar, bool eliminar, bool cancelar)
        {
            btnNuevo.Enabled = nuevo;
            btnGuardar.Enabled = guardar;
            btnActualizar.Enabled = actualizar;
            btnEliminar.Enabled = eliminar;
            btnCancelar.Enabled = cancelar;
        }
        private void CargarDatos()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    string query = "SELECT AlumnoID, Nombres, Apellidos, FechaNacimiento, DNI, Direccion, Telefono FROM Alumnos";
                    SqlDataAdapter da = new SqlDataAdapter(query, cn);
                    dtAlumnos.Clear();
                    da.Fill(dtAlumnos);
                    dgvAlumnos.DataSource = dtAlumnos;
                }

                dgvAlumnos.ReadOnly = true;
                dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAlumnos.MultiSelect = false;
                dgvAlumnos.AllowUserToAddRows = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }
        private bool ValidarControles()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return false;
            }

            if (!Regex.IsMatch(txtDNI.Text, @"^\d{8}$"))
            {
                MessageBox.Show("El DNI debe tener 8 dígitos");
                txtDNI.Focus();
                return false;
            }

            if (!Regex.IsMatch(txtTelefono.Text, @"^\d{9,15}$"))
            {
                MessageBox.Show("El teléfono debe tener al menos 9 dígitos");
                txtTelefono.Focus();
                return false;
            }

            return true;
        }
        private bool DniDuplicado(string dni, int idExcluir = -1)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Alumnos WHERE DNI=@dni AND AlumnoID <> @id", cn);
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@id", idExcluir);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            ControlarBotones(false, true, false, false, true);
            alumnoSeleccionadoID = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarControles()) return;

            if (DniDuplicado(txtDNI.Text.Trim()))
            {
                MessageBox.Show("El DNI ya existe.");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Alumnos (Nombres, Apellidos, FechaNacimiento, DNI, Direccion, Telefono) " +
                        "VALUES (@n,@a,@f,@d,@di,@t)", cn);

                    cmd.Parameters.AddWithValue("@n", txtNombres.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@a", txtApellidos.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@f", dtpFechaNac.Value);
                    cmd.Parameters.AddWithValue("@d", txtDNI.Text.Trim());
                    cmd.Parameters.AddWithValue("@di", txtDireccion.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@t", txtTelefono.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Alumno registrado correctamente");
                Limpiar();
                CargarDatos();
                ControlarBotones(true, false, false, true, false);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }

        }

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow f = dgvAlumnos.Rows[e.RowIndex];

                alumnoSeleccionadoID = Convert.ToInt32(f.Cells["AlumnoID"].Value);
                txtNombres.Text = f.Cells["Nombres"].Value.ToString();
                txtApellidos.Text = f.Cells["Apellidos"].Value.ToString();
                dtpFechaNac.Value = Convert.ToDateTime(f.Cells["FechaNacimiento"].Value);
                txtDNI.Text = f.Cells["DNI"].Value.ToString();
                txtDireccion.Text = f.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = f.Cells["Telefono"].Value.ToString();

                ControlarBotones(false, false, true, true, true);
            }

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (alumnoSeleccionadoID == -1)
            {
                MessageBox.Show("Seleccione un alumno.");
                return;
            }

            if (!ValidarControles()) return;

            if (DniDuplicado(txtDNI.Text.Trim(), alumnoSeleccionadoID))
            {
                MessageBox.Show("El DNI ya existe en otro registro.");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Alumnos SET Nombres=@n, Apellidos=@a, FechaNacimiento=@f, DNI=@d, Direccion=@di, Telefono=@t " +
                        "WHERE AlumnoID=@id", cn);

                    cmd.Parameters.AddWithValue("@n", txtNombres.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@a", txtApellidos.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@f", dtpFechaNac.Value);
                    cmd.Parameters.AddWithValue("@d", txtDNI.Text.Trim());
                    cmd.Parameters.AddWithValue("@di", txtDireccion.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@t", txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", alumnoSeleccionadoID);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Datos actualizados correctamente");
                Limpiar();
                CargarDatos();
                ControlarBotones(true, false, false, false, false);
                alumnoSeleccionadoID = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (alumnoSeleccionadoID == -1)
            {
                MessageBox.Show("Seleccione un alumno.");
                return;
            }

            if (MessageBox.Show("¿Eliminar este alumno?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Alumnos WHERE AlumnoID=@id", cn);

                    cmd.Parameters.AddWithValue("@id", alumnoSeleccionadoID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Alumno eliminado");
                Limpiar();
                CargarDatos();
                ControlarBotones(true, false, false, false, false);
                alumnoSeleccionadoID = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            ControlarBotones(true, false, false, true, false);
            alumnoSeleccionadoID = -1;
        }
        private void Limpiar()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtDNI.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            dtpFechaNac.Value = DateTime.Now;
        }

        private void lblNombres_Click(object sender, EventArgs e)
        {

        }

        private void txtNombres_TextChanged(object sender, EventArgs e)
        {
            txtNombres.Text = txtNombres.Text.ToUpper();
            txtNombres.SelectionStart = txtNombres.Text.Length;
        }

        private void txtApellidos_TextChanged(object sender, EventArgs e)
        {
            txtApellidos.Text = txtApellidos.Text.ToUpper();
            txtApellidos.SelectionStart = txtApellidos.Text.Length;
        }

        private void txtDireccion_TextChanged(object sender, EventArgs e)
        {
            txtDireccion.Text = txtDireccion.Text.ToUpper();
            txtDireccion.SelectionStart = txtDireccion.Text.Length;
        }

        private void txtDNI_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string f = txtBuscar.Text.Trim();

            DataView dv = dtAlumnos.DefaultView;
            dv.RowFilter = string.Format(
                "Nombres LIKE '%{0}%' OR Apellidos LIKE '%{0}%' OR DNI LIKE '%{0}%'",
                f.Replace("'", "''")
            );

            dgvAlumnos.DataSource = dv;

        }
    }

}
