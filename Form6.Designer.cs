namespace CRUD_MELI2
{
    partial class frmMatriculas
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
            lblRegistroMatricula = new Label();
            lblAlumno = new Label();
            lblCurso = new Label();
            lblAnioEscolar = new Label();
            label5 = new Label();
            lblBuscar = new Label();
            cboAlumno = new ComboBox();
            cboCurso = new ComboBox();
            txtAnioEscolar = new TextBox();
            dgvMatriculas = new DataGridView();
            dtpFechaMatricula = new DateTimePicker();
            txtBuscar = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMatriculas).BeginInit();
            SuspendLayout();
            // 
            // lblRegistroMatricula
            // 
            lblRegistroMatricula.AutoSize = true;
            lblRegistroMatricula.ForeColor = SystemColors.MenuHighlight;
            lblRegistroMatricula.Location = new Point(250, 24);
            lblRegistroMatricula.Name = "lblRegistroMatricula";
            lblRegistroMatricula.Size = new Size(143, 15);
            lblRegistroMatricula.TabIndex = 0;
            lblRegistroMatricula.Text = "REGISTRO DE MATRICULA";
            lblRegistroMatricula.TextAlign = ContentAlignment.TopRight;
            // 
            // lblAlumno
            // 
            lblAlumno.AutoSize = true;
            lblAlumno.Location = new Point(21, 105);
            lblAlumno.Name = "lblAlumno";
            lblAlumno.Size = new Size(58, 15);
            lblAlumno.TabIndex = 1;
            lblAlumno.Text = "ALUMNO";
            // 
            // lblCurso
            // 
            lblCurso.AutoSize = true;
            lblCurso.Location = new Point(21, 145);
            lblCurso.Name = "lblCurso";
            lblCurso.Size = new Size(45, 15);
            lblCurso.TabIndex = 2;
            lblCurso.Text = "CURSO";
            // 
            // lblAnioEscolar
            // 
            lblAnioEscolar.AutoSize = true;
            lblAnioEscolar.Location = new Point(21, 184);
            lblAnioEscolar.Name = "lblAnioEscolar";
            lblAnioEscolar.Size = new Size(86, 15);
            lblAnioEscolar.TabIndex = 3;
            lblAnioEscolar.Text = "AÑO ESCOLAR";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 213);
            label5.Name = "label5";
            label5.Size = new Size(128, 15);
            label5.TabIndex = 4;
            label5.Text = "FECHA DE MATRICULA";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(21, 249);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(51, 15);
            lblBuscar.TabIndex = 5;
            lblBuscar.Text = "BUSCAR";
            // 
            // cboAlumno
            // 
            cboAlumno.FormattingEnabled = true;
            cboAlumno.Location = new Point(170, 97);
            cboAlumno.Name = "cboAlumno";
            cboAlumno.Size = new Size(249, 23);
            cboAlumno.TabIndex = 6;
            // 
            // cboCurso
            // 
            cboCurso.FormattingEnabled = true;
            cboCurso.Location = new Point(170, 137);
            cboCurso.Name = "cboCurso";
            cboCurso.Size = new Size(249, 23);
            cboCurso.TabIndex = 7;
            // 
            // txtAnioEscolar
            // 
            txtAnioEscolar.Location = new Point(170, 176);
            txtAnioEscolar.Name = "txtAnioEscolar";
            txtAnioEscolar.Size = new Size(249, 23);
            txtAnioEscolar.TabIndex = 8;
            // 
            // dgvMatriculas
            // 
            dgvMatriculas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMatriculas.Location = new Point(64, 288);
            dgvMatriculas.Name = "dgvMatriculas";
            dgvMatriculas.Size = new Size(536, 150);
            dgvMatriculas.TabIndex = 9;
            dgvMatriculas.CellContentClick += dgvMatriculas_CellContentClick;
            // 
            // dtpFechaMatricula
            // 
            dtpFechaMatricula.Location = new Point(170, 205);
            dtpFechaMatricula.Name = "dtpFechaMatricula";
            dtpFechaMatricula.Size = new Size(249, 23);
            dtpFechaMatricula.TabIndex = 10;
            dtpFechaMatricula.ValueChanged += dtpFechaMatricula_ValueChanged;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(170, 241);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(249, 23);
            txtBuscar.TabIndex = 11;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(532, 89);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(84, 23);
            btnNuevo.TabIndex = 12;
            btnNuevo.Text = "&NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(532, 124);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(84, 23);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "&GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(532, 159);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(84, 23);
            btnActualizar.TabIndex = 14;
            btnActualizar.Text = "&ACTUALIZAR";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(532, 197);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(84, 23);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "&ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(532, 226);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(84, 23);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "&CACELAR";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // frmMatriculas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(txtBuscar);
            Controls.Add(dtpFechaMatricula);
            Controls.Add(dgvMatriculas);
            Controls.Add(txtAnioEscolar);
            Controls.Add(cboCurso);
            Controls.Add(cboAlumno);
            Controls.Add(lblBuscar);
            Controls.Add(label5);
            Controls.Add(lblAnioEscolar);
            Controls.Add(lblCurso);
            Controls.Add(lblAlumno);
            Controls.Add(lblRegistroMatricula);
            Name = "frmMatriculas";
            Text = "Matriculas";
            Load += frmMatriculas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMatriculas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegistroMatricula;
        private Label lblAlumno;
        private Label lblCurso;
        private Label lblAnioEscolar;
        private Label label5;
        private Label lblBuscar;
        private ComboBox cboAlumno;
        private ComboBox cboCurso;
        private TextBox txtAnioEscolar;
        private DataGridView dgvMatriculas;
        private DateTimePicker dtpFechaMatricula;
        private TextBox txtBuscar;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnCancelar;
    }
}