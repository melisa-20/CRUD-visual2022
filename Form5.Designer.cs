namespace CRUD_MELI2
{
    partial class frmImportarExportar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboTabla = new ComboBox();
            btnDescargarPlantilla = new Button();
            btnSeleccionarArchivo = new Button();
            btnImportar = new Button();
            btnExportar = new Button();
            txtRutaArchivo = new TextBox();
            dgvVistaPrevia = new DataGridView();
            lblTablaDestino = new Label();
            lblVistaPreviaArchivo = new Label();
            lblImportarExportar = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).BeginInit();
            SuspendLayout();
            // 
            // cboTabla
            // 
            cboTabla.FormattingEnabled = true;
            cboTabla.Location = new Point(181, 65);
            cboTabla.Name = "cboTabla";
            cboTabla.Size = new Size(419, 23);
            cboTabla.TabIndex = 0;
            // 
            // btnDescargarPlantilla
            // 
            btnDescargarPlantilla.Location = new Point(188, 124);
            btnDescargarPlantilla.Name = "btnDescargarPlantilla";
            btnDescargarPlantilla.Size = new Size(160, 23);
            btnDescargarPlantilla.TabIndex = 1;
            btnDescargarPlantilla.Text = "DESCARGAR PLANTILLA";
            btnDescargarPlantilla.UseVisualStyleBackColor = true;
            btnDescargarPlantilla.Click += btnDescargarPlantilla_Click;
            // 
            // btnSeleccionarArchivo
            // 
            btnSeleccionarArchivo.Location = new Point(354, 124);
            btnSeleccionarArchivo.Name = "btnSeleccionarArchivo";
            btnSeleccionarArchivo.Size = new Size(170, 23);
            btnSeleccionarArchivo.TabIndex = 2;
            btnSeleccionarArchivo.Text = "SELECCIONAR ARCHIVO";
            btnSeleccionarArchivo.UseVisualStyleBackColor = true;
            btnSeleccionarArchivo.Click += btnSeleccionarArchivo_Click;
            // 
            // btnImportar
            // 
            btnImportar.Location = new Point(545, 124);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(75, 23);
            btnImportar.TabIndex = 3;
            btnImportar.Text = "IMPORTAR";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(639, 124);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(75, 23);
            btnExportar.TabIndex = 4;
            btnExportar.Text = "EXPORTAR";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // txtRutaArchivo
            // 
            txtRutaArchivo.Location = new Point(188, 195);
            txtRutaArchivo.Name = "txtRutaArchivo";
            txtRutaArchivo.Size = new Size(419, 23);
            txtRutaArchivo.TabIndex = 5;
            // 
            // dgvVistaPrevia
            // 
            dgvVistaPrevia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVistaPrevia.Location = new Point(145, 270);
            dgvVistaPrevia.Name = "dgvVistaPrevia";
            dgvVistaPrevia.Size = new Size(545, 168);
            dgvVistaPrevia.TabIndex = 6;
            dgvVistaPrevia.CellContentClick += dgvVistaPrevia_CellContentClick;
            // 
            // lblTablaDestino
            // 
            lblTablaDestino.AutoSize = true;
            lblTablaDestino.Location = new Point(35, 73);
            lblTablaDestino.Name = "lblTablaDestino";
            lblTablaDestino.Size = new Size(79, 15);
            lblTablaDestino.TabIndex = 7;
            lblTablaDestino.Text = "Tabla destino:";
            // 
            // lblVistaPreviaArchivo
            // 
            lblVistaPreviaArchivo.AutoSize = true;
            lblVistaPreviaArchivo.Location = new Point(35, 203);
            lblVistaPreviaArchivo.Name = "lblVistaPreviaArchivo";
            lblVistaPreviaArchivo.Size = new Size(125, 15);
            lblVistaPreviaArchivo.TabIndex = 8;
            lblVistaPreviaArchivo.Text = "Vista previa de archivo";
            // 
            // lblImportarExportar
            // 
            lblImportarExportar.AutoSize = true;
            lblImportarExportar.Location = new Point(354, 18);
            lblImportarExportar.Name = "lblImportarExportar";
            lblImportarExportar.Size = new Size(131, 15);
            lblImportarExportar.TabIndex = 9;
            lblImportarExportar.Text = "IMPORTAR Y EXPORTAR";
            // 
            // frmImportarExportar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblImportarExportar);
            Controls.Add(lblVistaPreviaArchivo);
            Controls.Add(lblTablaDestino);
            Controls.Add(dgvVistaPrevia);
            Controls.Add(txtRutaArchivo);
            Controls.Add(btnExportar);
            Controls.Add(btnImportar);
            Controls.Add(btnSeleccionarArchivo);
            Controls.Add(btnDescargarPlantilla);
            Controls.Add(cboTabla);
            Name = "frmImportarExportar";
            Text = "Form5";
            Load += frmImportarExportar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboTabla;
        private Button btnDescargarPlantilla;
        private Button btnSeleccionarArchivo;
        private Button btnImportar;
        private Button btnExportar;
        private TextBox txtRutaArchivo;
        private DataGridView dgvVistaPrevia;
        private Label lblTablaDestino;
        private Label lblVistaPreviaArchivo;
        private Label lblImportarExportar;
    }
}