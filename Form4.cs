using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_MELI2
{
    public partial class frmCursos : Form
    {
        string conexion = "Server=AP2-PC06\\SQLEXPRESS;Database=ColegioDB;Integrated Security=True;TrustServerCertificate=True;";
        DataTable dtCursos = new DataTable();
        int cursoIDSeleccionado = -1;
        public frmCursos()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmCursos_Load(object sender, EventArgs e)
        {
            CargarDocentes();
            CargarCursos();
            Limpiar();
            ControlarBotones(true, false, false, true, false);
            EncenderControles(false);
        }
        private void CargarAreas()
        {
            cboArea.Items.Clear();
            cboArea.Items.Add("MATEMÁTICAS");
            cboArea.Items.Add("COMUNICACIÓN");
            cboArea.Items.Add("CIENCIA");
            cboArea.Items.Add("TECNOLOGÍA");
            cboArea.Items.Add("ARTE");
            cboArea.Items.Add("DEPORTE");
            cboArea.SelectedIndex = -1;
        }
        private string ObtenerNivel()
        {
            if (rbInicial.Checked) return "INICIAL";
            if (rbIntermedio.Checked) return "INTERMEDIO";
            if (rbAvanzado.Checked) return "AVANZADO";
            return "";
        }
        private void SeleccionarNivel(string nivel)
        {
            switch (nivel)
            {
                case "INICIAL": rbInicial.Checked = true; break;
                case "INTERMEDIO": rbIntermedio.Checked = true; break;
                case "AVANZADO": rbAvanzado.Checked = true; break;
            }
        }


        private bool ValidarControles()
        {
            if (string.IsNullOrWhiteSpace(txtNombreCurso.Text))
            {
                MessageBox.Show("Ingrese el nombre del curso.");
                return false;
            }

            if (!rbInicial.Checked && !rbIntermedio.Checked && !rbAvanzado.Checked)
            {
                MessageBox.Show("Seleccione un nivel.");
                return false;
            }

            if (cboArea.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un área.");
                return false;
            }

            if (cboDocente.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un docente.");
                return false;
            }

            return true;
        }




        private void lblCrudCursos_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarControles()) return;

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Cursos (NombreCurso, Nivel, Area, DocenteID) VALUES (@n,@lv,@a,@d)", cn);

                    cmd.Parameters.AddWithValue("@n", txtNombreCurso.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@lv", ObtenerNivel());
                    cmd.Parameters.AddWithValue("@a", cboArea.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@d", cboDocente.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Curso registrado correctamente.");
                Limpiar();
                CargarCursos();
                ControlarBotones(true, false, false, false, false);
                EncenderControles(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void dgvCursos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCursos.Rows[e.RowIndex];

                cursoIDSeleccionado = Convert.ToInt32(fila.Cells["CursoID"].Value);
                txtNombreCurso.Text = fila.Cells["NombreCurso"].Value.ToString();
                SeleccionarNivel(fila.Cells["Nivel"].Value.ToString());
                cboArea.SelectedItem = fila.Cells["Area"].Value.ToString();
                cboDocente.SelectedValue = fila.Cells["DocenteID"].Value;

                EncenderControles(true);
                ControlarBotones(false, false, true, false, true);
            }

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!ValidarControles()) return;

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Cursos SET NombreCurso=@n, Nivel=@lv, Area=@a, DocenteID=@d WHERE CursoID=@id", cn);

                    cmd.Parameters.AddWithValue("@n", txtNombreCurso.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@lv", ObtenerNivel());
                    cmd.Parameters.AddWithValue("@a", cboArea.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@d", cboDocente.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", cursoIDSeleccionado);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Curso actualizado correctamente.");
                CargarCursos();
                Limpiar();
                EncenderControles(false);
                ControlarBotones(true, false, false, true, false);
                cursoIDSeleccionado = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }

        }
        private void CargarDocentes()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    string sql = "SELECT DocenteID, (Nombres + ' ' + Apellidos) AS Docente FROM Docentes";
                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboDocente.DataSource = dt;
                    cboDocente.DisplayMember = "Docente";
                    cboDocente.ValueMember = "DocenteID";
                    cboDocente.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar docentes: " + ex.Message);
            }
        }
        private void CargarCursos()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    string query = @"SELECT C.CursoID, C.NombreCurso, C.Nivel, C.Area, 
                             C.DocenteID, (D.Nombres + ' ' + D.Apellidos) AS Docente
                             FROM Cursos C 
                             INNER JOIN Docentes D ON C.DocenteID = D.DocenteID";

                    SqlDataAdapter da = new SqlDataAdapter(query, cn);
                    dtCursos.Clear();
                    da.Fill(dtCursos);
                    dgvCursos.DataSource = dtCursos;

                    dgvCursos.ReadOnly = true;
                    dgvCursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvCursos.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cursos: " + ex.Message);
            }

        }
        private void Limpiar()
        {
            txtNombreCurso.Clear();

            // RadioButtons de nivel
            rbInicial.Checked = false;
            rbIntermedio.Checked = false;
            rbAvanzado.Checked = false;

            // ComboBox Área
            cboArea.SelectedIndex = -1;

            // Combo docente (FK)
            cboDocente.SelectedIndex = -1;

            // Buscar
            txtBuscar.Clear();

            cursoIDSeleccionado = -1;
        }
        private void EncenderControles(bool estado)
        {
            txtNombreCurso.Enabled = estado;

            rbInicial.Enabled = estado;
            rbIntermedio.Enabled = estado;
            rbAvanzado.Enabled = estado;

            cboArea.Enabled = estado;
            cboDocente.Enabled = estado;
        }
        private void ControlarBotones(bool nuevo, bool guardar, bool actualizar, bool eliminar, bool cancelar)
        {
            btnNuevo.Enabled = nuevo;
            btnGuardar.Enabled = guardar;
            btnActualizar.Enabled = actualizar;
            btnEliminar.Enabled = eliminar;
            btnCancelar.Enabled = cancelar;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            EncenderControles(true);
            ControlarBotones(false, true, false, false, true);
            txtNombreCurso.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            EncenderControles(false);
            ControlarBotones(true, false, false, true, false);

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (cursoIDSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un curso para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Confirmación
            DialogResult r = MessageBox.Show("¿Está seguro de eliminar este curso?",
                                             "Confirmación",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);

            if (r == DialogResult.No) return;

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Cursos WHERE CursoID = @id", cn);

                    cmd.Parameters.AddWithValue("@id", cursoIDSeleccionado);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Curso eliminado correctamente.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reiniciar vista
                Limpiar();
                EncenderControles(false);
                ControlarBotones(true, false, false, false, false);
                CargarCursos();
                cursoIDSeleccionado = -1;
            }
            catch (SqlException ex)
            {
                // Error típico cuando el curso está relacionado en MATRÍCULAS
                MessageBox.Show("No se puede eliminar el curso porque está relacionado con otros registros.\n\n" +
                                "Detalle técnico: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message,
                                "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}

