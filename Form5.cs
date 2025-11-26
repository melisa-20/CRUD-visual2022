using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class frmImportarExportar : Form
    {
        string conexion = "Server=AP2-PC06\\SQLEXPRESS;Database=ColegioDB;Integrated Security=True;";
        string ultimoArchivoImportado = "";
        DataTable dtExcel = new DataTable();
        public frmImportarExportar()
        {
            InitializeComponent();
        }


        private void btnImportar_Click(object sender, EventArgs e)
        {
            // Archivo seleccionado
            if (string.IsNullOrWhiteSpace(txtRutaArchivo.Text))
            {
                MessageBox.Show("Debe seleccionar un archivo.", "Aviso");
                return;
            }

            string ruta = txtRutaArchivo.Text;

            // Validar duplicación
            if (ruta == ultimoArchivoImportado)
            {
                MessageBox.Show("Este archivo ya fue importado anteriormente.\nSeleccione otro archivo.",
                                "Archivo duplicado");
                return;
            }

            // Archivo en uso
            try
            {
                using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.None)) { }
            }
            catch
            {
                MessageBox.Show("El archivo está siendo usado por otra aplicación.\nCierre Excel.",
                                "Archivo en uso");
                return;
            }

            // Validar extensión
            string extension = Path.GetExtension(ruta).ToLower();
            if (extension != ".xls" && extension != ".xlsx")
            {
                MessageBox.Show("Formato incorrecto.\nDebe seleccionar un archivo Excel.",
                                "Error de formato");
                return;
            }

            // Validar estructura por tabla
            string tabla = cboTabla.SelectedItem.ToString();
            string[] columnasRequeridas = null;

            if (tabla == "Docentes")
            {
                columnasRequeridas = new string[]
                { "DNI", "Nombres", "Apellidos", "Especialidad", "Telefono" };
            }
            else if (tabla == "Alumnos")
            {
                columnasRequeridas = new string[]
                { "DNI", "Nombres", "Apellidos", "FechaNacimiento", "Direccion", "Telefono" };
            }
            else if (tabla == "Cursos")
            {
                columnasRequeridas = new string[]
                { "NombreCurso", "Nivel", "Area", "DocenteID" };
            }

            foreach (string col in columnasRequeridas)
            {
                if (!dtExcel.Columns.Contains(col))
                {
                    MessageBox.Show("La estructura del archivo no corresponde a la tabla seleccionada.\n" +
                                    $"Falta la columna: {col}",
                                    "Formato no válido");
                    return;
                }

            }
        }


        private void frmImportarExportar_Load(object sender, EventArgs e)
        {
            cboTabla.Items.Add("Docentes");
            cboTabla.Items.Add("Alumnos");
            cboTabla.Items.Add("Cursos");
            cboTabla.SelectedIndex = 0;

        }

        private void btnSeleccionarArchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Excel Files|*.xls;*.xlsx"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtRutaArchivo.Text = ofd.FileName;
                CargarExcel(ofd.FileName);
            }

        }
        private void CargarExcel(string ruta)
        {
            try
            {
                using (var workbook = new XLWorkbook(ruta))
                {
                    var hoja = workbook.Worksheet(1);
                    dtExcel = new DataTable();
                    bool primeraFila = true;

                    foreach (var fila in hoja.Rows())
                    {
                        if (primeraFila)
                        {
                            foreach (var celda in fila.Cells())
                                dtExcel.Columns.Add(celda.Value.ToString().Trim());
                            primeraFila = false;
                        }
                        else
                        {
                            dtExcel.Rows.Add(fila.Cells().Select(c => c.Value.ToString()).ToArray());
                        }
                    }

                    dgvVistaPrevia.DataSource = dtExcel;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer archivo Excel:\n" + ex.Message,
                                "Error de lectura", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            string tabla = cboTabla.SelectedItem.ToString();
            DataTable dtExport = new DataTable();

            try
            {
                // Cargar datos desde SQL
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    string query = "";

                    if (tabla == "Docentes")
                        query = "SELECT DNI, Nombres, Apellidos, Especialidad, Telefono FROM Docentes";

                    else if (tabla == "Alumnos")
                        query = "SELECT DNI, Nombres, Apellidos, FechaNacimiento, Direccion, Telefono FROM Alumnos";

                    else if (tabla == "Cursos")
                        query = "SELECT NombreCurso, Nivel, Area, DocenteID FROM Cursos";

                    SqlDataAdapter da = new SqlDataAdapter(query, cn);
                    da.Fill(dtExport);
                }

                if (dtExport.Rows.Count == 0)
                {
                    MessageBox.Show("No existen datos para exportar.",
                                    "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Guardar archivo Excel
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Excel (*.xlsx)|*.xlsx";
                save.FileName = $"{tabla}_Exportado.xlsx";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        wb.Worksheets.Add(dtExport, tabla);
                        wb.SaveAs(save.FileName);
                    }

                    MessageBox.Show($"Datos de {tabla} exportados correctamente.",
                                    "Exportación exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar Excel:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }


        }

        private void btnDescargarPlantilla_Click(object sender, EventArgs e)
        {
            string tabla = cboTabla.SelectedItem.ToString();
            DataTable plantilla = new DataTable();

            // ----------------- ESTRUCTURA DE PLANTILLA SEGÚN TABLA -----------------
            if (tabla == "Docentes")
            {
                plantilla.Columns.Add("DNI");
                plantilla.Columns.Add("Nombres");
                plantilla.Columns.Add("Apellidos");
                plantilla.Columns.Add("Especialidad");
                plantilla.Columns.Add("Telefono");
            }
            else if (tabla == "Alumnos")
            {
                plantilla.Columns.Add("DNI");
                plantilla.Columns.Add("Nombres");
                plantilla.Columns.Add("Apellidos");
                plantilla.Columns.Add("FechaNacimiento");
                plantilla.Columns.Add("Direccion");
                plantilla.Columns.Add("Telefono");
            }
            else if (tabla == "Cursos")
            {
                plantilla.Columns.Add("NombreCurso");
                plantilla.Columns.Add("Nivel");
                plantilla.Columns.Add("Area");
                plantilla.Columns.Add("DocenteID");
            }

            // ----------------- DIÁLOGO PARA GUARDAR PLANTILLA -----------------
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Archivo Excel (*.xlsx)|*.xlsx";
            save.FileName = $"Plantilla_{tabla}.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        wb.Worksheets.Add(plantilla, tabla);
                        wb.SaveAs(save.FileName);
                    }

                    MessageBox.Show("Plantilla descargada correctamente.",
                                    "Plantilla generada",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar plantilla:\n" + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                }
            }
        }

        private void dgvVistaPrevia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
                                                                                                                                          
        }
    }
}
