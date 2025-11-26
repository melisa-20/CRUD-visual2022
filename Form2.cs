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
    public partial class frmEstudiante : Form
    {
        private int estudianteSeleccionadoID = -1;
        public frmEstudiante()
        {
            InitializeComponent();
        }
        private void ControlarBotones(bool nuevo, bool guardar, bool actualizar, bool eliminar, bool cancelar)
        {
            btnNuevo.Enabled = nuevo;
            btnGuardar.Enabled = guardar;
            btnActualizar.Enabled = actualizar;
            btnEliminar.Enabled = eliminar;
            btnCancelar.Enabled = cancelar;
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarControles()) return;
            txtNombre.TextChanged += txtNombre_TextChanged_1;
            txtApellido.TextChanged += txtApellido_TextChanged_1;
            txtEspecialidad.TextChanged += txtEspecialidad_TextChanged_1;
            try
            {
                using (SqlConnection cn = Conexion.Conectar())
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    // Validar duplicado de DNI
                    if (DniDuplicado(txtDNI.Text.Trim()))
                    {
                        MessageBox.Show("El DNI ingresado ya existe en otro registro.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDNI.Focus();
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Docentes (Nombres, Apellidos, Especialidad, DNI, Telefono) VALUES (@n, @a, @e, @d, @t)", cn);
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", txtEspecialidad.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDNI.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", txtTelefono.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Docente guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarControles();
                    CargarDatos();
                    ControlarBotones(true, false, false, false, false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void TxtEspecialidad_TextChanged(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void frmEstudiante_Load(object sender, EventArgs e)
        {
            CargarDatos();
            Sugerencias();
            txtNombre.TextChanged += txtNombre_TextChanged_1;
            txtApellido.TextChanged += txtApellido_TextChanged_1;
            txtEspecialidad.TextChanged += txtEspecialidad_TextChanged_1;
            ControlarBotones(true, false, false, true, false);

        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {

            LimpiarControles();
            ControlarBotones(false, true, false, false, true);
            estudianteSeleccionadoID = -1;

        }
        private void CargarDatos()
        {
            using (SqlConnection cn = Conexion.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Docentes", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDocentes.DataSource = dt;

                dgvDocentes.ReadOnly = true;
                dgvDocentes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDocentes.MultiSelect = false;
                dgvDocentes.AllowUserToAddRows = false;
                dgvDocentes.AllowUserToDeleteRows = false;
                dgvDocentes.AllowUserToResizeRows = false;
                dgvDocentes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
        private bool ValidarControles()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEspecialidad.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Advertencia");
                return false;
            }

            if (!Regex.IsMatch(txtDNI.Text, @"^\d{8}$"))
            {
                MessageBox.Show("El DNI debe tener 8 dígitos numéricos");
                txtDNI.Focus();
                return false;
            }

            if (!Regex.IsMatch(txtTelefono.Text, @"^9\d{8}$"))
            {
                MessageBox.Show("El teléfono debe empezar con 9 y tener 9 dígitos");
                txtTelefono.Focus();
                return false;
            }

            return true;
        }
        private void LimpiarControles()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEspecialidad.Clear();
            txtDNI.Clear();
            txtTelefono.Clear();
            txtNombre.Focus();
        }


        // === SUGERENCIAS (Texto predictivo) ===
        private void Sugerencias()
        {
            txtEspecialidad.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtEspecialidad.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection especialidades = new AutoCompleteStringCollection();
            especialidades.AddRange(new string[]
            {
                "Matemática", "Comunicación", "Computación e Informática",
                "Ciencia y Tecnología", "Educación Física", "Historia", "Inglés"
            });
            txtEspecialidad.AutoCompleteCustomSource = especialidades;
        }


        private bool DniDuplicado(string dni, int idExcluir = -1)
        {
            using (SqlConnection cn = Conexion.Conectar())
            {
                if (cn.State == ConnectionState.Closed)
                    cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Docentes WHERE DNI = @dni AND DocenteID <> @id", cn);
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@id", idExcluir);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0; // Retorna true si ya existe
            }

        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            LimpiarControles();
            ControlarBotones(false, true, false, false, true);
            estudianteSeleccionadoID = -1;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDocentes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro para eliminar");
                return;
            }

            DialogResult r = MessageBox.Show("¿Desea eliminar este docente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;

            int id = Convert.ToInt32(dgvDocentes.CurrentRow.Cells["DocenteID"].Value);
            try
            {
                using (SqlConnection cn = Conexion.Conectar())
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Docentes WHERE DocenteID=@id", cn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Docente eliminado correctamente");
                    CargarDatos();
                    LimpiarControles();
                    ControlarBotones(true, false, false, true, true);
                    estudianteSeleccionadoID = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void txtDNI_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvDocentes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //dgvDocentes.CellDoubleClick += dgvDocentes_CellDoubleClick;

            if (e.RowIndex >= 0) // Verifica que se haya hecho clic en una fila válida
            {
                DataGridViewRow fila = dgvDocentes.Rows[e.RowIndex];

                // Cargar los valores en los controles
                txtNombre.Text = fila.Cells["Nombres"].Value.ToString();
                txtApellido.Text = fila.Cells["Apellidos"].Value.ToString();
                txtEspecialidad.Text = fila.Cells["Especialidad"].Value.ToString();
                txtDNI.Text = fila.Cells["DNI"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();

                // Guardamos el ID del docente seleccionado en una variable para actualizar
                estudianteSeleccionadoID = Convert.ToInt32(fila.Cells["DocenteID"].Value);

                // Opcional: deshabilitar el botón Guardar y habilitar Actualizar
                ControlarBotones(false, false, true, false, true);
            }
        }

        private void txtEspecialidad_TextChanged_1(object sender, EventArgs e)
        {
            txtEspecialidad.Text = txtEspecialidad.Text.ToUpper();
            txtEspecialidad.SelectionStart = txtEspecialidad.Text.Length;
        }

        private void txtApellido_TextChanged_1(object sender, EventArgs e)
        {
            txtApellido.Text = txtApellido.Text.ToUpper();
            txtApellido.SelectionStart = txtApellido.Text.Length;
        }

        private void txtNombre_TextChanged_1(object sender, EventArgs e)
        {
            txtNombre.Text = txtNombre.Text.ToUpper();
            txtNombre.SelectionStart = txtNombre.Text.Length;
        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEspecialidad.Clear();
            txtDNI.Clear();
            txtTelefono.Clear();

            txtNombre.Focus();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (estudianteSeleccionadoID == -1)
            {
                MessageBox.Show("Seleccione un docente haciendo doble clic en la tabla.");
                return;
            }

            if (!ValidarControles()) return;

            try
            {
                using (SqlConnection cn = Conexion.Conectar())
                {
                    if (cn.State == ConnectionState.Closed)
                        cn.Open();

                    // Asegura que los datos estén en mayúsculas
                    txtNombre.Text = txtNombre.Text.Trim().ToUpper();
                    txtApellido.Text = txtApellido.Text.Trim().ToUpper();
                    txtEspecialidad.Text = txtEspecialidad.Text.Trim().ToUpper();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Docentes SET Nombres=@n, Apellidos=@a, Especialidad=@e, DNI=@d, Telefono=@t WHERE DocenteID=@id", cn);

                    cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@a", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@e", txtEspecialidad.Text);
                    cmd.Parameters.AddWithValue("@d", txtDNI.Text);
                    cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@id", estudianteSeleccionadoID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Docente actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


                LimpiarControles();
                CargarDatos();
                estudianteSeleccionadoID = -1; // Resetea el ID
                ControlarBotones(true, false, false, true, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void txtDNI_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
