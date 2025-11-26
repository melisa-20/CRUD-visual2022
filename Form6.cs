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
    public partial class frmMatriculas : Form
    {
        string conexion = "Server=AP2-PC06\\SQLEXPRESS;Database=ColegioDB;Integrated Security=True;";
        int matriculaIDSeleccionada = -1;


        public frmMatriculas()
        {
            InitializeComponent();
        }

        private void dtpFechaMatricula_ValueChanged(object sender, EventArgs e)
        {

        }

        private void frmMatriculas_Load(object sender, EventArgs e)
        {
            CargarAlumnos();
            CargarCursos();
            CargarMatriculas();

            Limpiar();
            EncenderControles(false);
            ControlarBotones(true, false, false, false, false);
        }
        private void CargarAlumnos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT AlumnoID, (Nombres + ' ' + Apellidos) AS Alumno FROM Alumnos", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboAlumno.DataSource = dt;
                cboAlumno.DisplayMember = "Alumno";
                cboAlumno.ValueMember = "AlumnoID";
                cboAlumno.SelectedIndex = -1;
            }
        }
        private void CargarCursos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT CursoID, NombreCurso FROM Cursos", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboCurso.DataSource = dt;
                cboCurso.DisplayMember = "NombreCurso";
                cboCurso.ValueMember = "CursoID";
                cboCurso.SelectedIndex = -1;
            }
        }
        private void CargarMatriculas()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT M.MatriculaID, A.Nombres + ' ' + A.Apellidos AS Alumno, " +
                    "C.NombreCurso AS Curso, M.AñoEscolar, M.FechaMatricula " +
                    "FROM Matriculas M " +
                    "INNER JOIN Alumnos A ON M.AlumnoID = A.AlumnoID " +
                    "INNER JOIN Cursos C ON M.CursoID = C.CursoID", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMatriculas.DataSource = dt;

                dgvMatriculas.ReadOnly = true;
                dgvMatriculas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMatriculas.MultiSelect = false;
                dgvMatriculas.AllowUserToAddRows = false;
                dgvMatriculas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
        private void Limpiar()
        {
            cboAlumno.SelectedIndex = -1;
            cboCurso.SelectedIndex = -1;
            txtAnioEscolar.Clear();
            dtpFechaMatricula.Value = DateTime.Now;

            matriculaIDSeleccionada = -1;
        }
        private void EncenderControles(bool estado)
        {
            cboAlumno.Enabled = estado;
            cboCurso.Enabled = estado;
            txtAnioEscolar.Enabled = estado;
            dtpFechaMatricula.Enabled = estado;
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
            cboAlumno.Focus();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboAlumno.SelectedIndex == -1 ||
                 cboCurso.SelectedIndex == -1 ||
                 string.IsNullOrWhiteSpace(txtAnioEscolar.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Validación");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    // Validar duplicado
                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Matriculas WHERE AlumnoID=@al AND CursoID=@cu AND AñoEscolar=@ae", cn);
                    check.Parameters.AddWithValue("@al", cboAlumno.SelectedValue);
                    check.Parameters.AddWithValue("@cu", cboCurso.SelectedValue);
                    check.Parameters.AddWithValue("@ae", txtAnioEscolar.Text);

                    int existe = Convert.ToInt32(check.ExecuteScalar());
                    if (existe > 0)
                    {
                        MessageBox.Show("La matrícula ya existe.", "Duplicado");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Matriculas (AlumnoID, CursoID, AñoEscolar, FechaMatricula) " +
                        "VALUES (@al, @cu, @ae, @fm)", cn);

                    cmd.Parameters.AddWithValue("@al", cboAlumno.SelectedValue);
                    cmd.Parameters.AddWithValue("@cu", cboCurso.SelectedValue);
                    cmd.Parameters.AddWithValue("@ae", txtAnioEscolar.Text);
                    cmd.Parameters.AddWithValue("@fm", dtpFechaMatricula.Value);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Matrícula registrada correctamente.");

                CargarMatriculas();
                Limpiar();
                EncenderControles(false);
                ControlarBotones(true, false, false, true, false);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (matriculaIDSeleccionada == -1)
            {
                MessageBox.Show("Seleccione una matrícula.");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Matriculas SET AlumnoID=@al, CursoID=@cu, AñoEscolar=@ae, FechaMatricula=@fm " +
                        "WHERE MatriculaID=@id", cn);

                    cmd.Parameters.AddWithValue("@al", cboAlumno.SelectedValue);
                    cmd.Parameters.AddWithValue("@cu", cboCurso.SelectedValue);
                    cmd.Parameters.AddWithValue("@ae", txtAnioEscolar.Text);
                    cmd.Parameters.AddWithValue("@fm", dtpFechaMatricula.Value);
                    cmd.Parameters.AddWithValue("@id", matriculaIDSeleccionada);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Matrícula actualizada correctamente.");

                CargarMatriculas();
                Limpiar();
                EncenderControles(false);
                ControlarBotones(true, false, false, false, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }

        }

        private void dgvMatriculas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                matriculaIDSeleccionada = Convert.ToInt32(dgvMatriculas.Rows[e.RowIndex].Cells["MatriculaID"].Value);

                cboAlumno.Text = dgvMatriculas.Rows[e.RowIndex].Cells["Alumno"].Value.ToString();
                cboCurso.Text = dgvMatriculas.Rows[e.RowIndex].Cells["Curso"].Value.ToString();
                txtAnioEscolar.Text = dgvMatriculas.Rows[e.RowIndex].Cells["AñoEscolar"].Value.ToString();
                dtpFechaMatricula.Value = Convert.ToDateTime(dgvMatriculas.Rows[e.RowIndex].Cells["FechaMatricula"].Value);

                EncenderControles(true);
                ControlarBotones(false, false, true, true, true);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (matriculaIDSeleccionada == -1)
            {
                MessageBox.Show("Seleccione una matrícula para eliminar.");
                return;
            }

            var r = MessageBox.Show("¿Seguro que desea eliminar esta matrícula?",
                                    "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r == DialogResult.No) return;

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand("DELETE FROM Matriculas WHERE MatriculaID=@id", cn);
                    cmd.Parameters.AddWithValue("@id", matriculaIDSeleccionada);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Matrícula eliminada correctamente.");

                CargarMatriculas();
                Limpiar();
                EncenderControles(false);
                ControlarBotones(true, false, false, true, false);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se puede eliminar porque está relacionada con otras tablas.\n" + ex.Message);
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            EncenderControles(false);
            ControlarBotones(true, false, false, true, false);

        }
    }
}
