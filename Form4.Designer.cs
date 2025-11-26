namespace CRUD_MELI2
{
    partial class frmCursos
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
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            rbInicial = new RadioButton();
            rbIntermedio = new RadioButton();
            rbAvanzado = new RadioButton();
            cboArea = new ComboBox();
            dgvCursos = new DataGridView();
            grupDatos = new GroupBox();
            cboDocente = new ComboBox();
            txtNombreCurso = new TextBox();
            lblDocente = new Label();
            lblArea = new Label();
            lblNivel = new Label();
            lblNombreCurso = new Label();
            txtBuscar = new TextBox();
            groupOpciones = new GroupBox();
            btnCancelar = new Button();
            lblBuscar = new Label();
            lblCrudCursos = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCursos).BeginInit();
            grupDatos.SuspendLayout();
            groupOpciones.SuspendLayout();
            SuspendLayout();
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(47, 30);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "&Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Location = new Point(47, 59);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Enabled = false;
            btnActualizar.Location = new Point(47, 88);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "&Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Enabled = false;
            btnEliminar.Location = new Point(47, 117);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "&Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // rbInicial
            // 
            rbInicial.AutoSize = true;
            rbInicial.Location = new Point(166, 69);
            rbInicial.Name = "rbInicial";
            rbInicial.Size = new Size(56, 19);
            rbInicial.TabIndex = 5;
            rbInicial.TabStop = true;
            rbInicial.Text = "Inicial";
            rbInicial.UseVisualStyleBackColor = true;
            // 
            // rbIntermedio
            // 
            rbIntermedio.AutoSize = true;
            rbIntermedio.Location = new Point(228, 69);
            rbIntermedio.Name = "rbIntermedio";
            rbIntermedio.Size = new Size(83, 19);
            rbIntermedio.TabIndex = 6;
            rbIntermedio.TabStop = true;
            rbIntermedio.Text = "Intermedio";
            rbIntermedio.UseVisualStyleBackColor = true;
            // 
            // rbAvanzado
            // 
            rbAvanzado.AutoSize = true;
            rbAvanzado.Location = new Point(317, 69);
            rbAvanzado.Name = "rbAvanzado";
            rbAvanzado.Size = new Size(77, 19);
            rbAvanzado.TabIndex = 7;
            rbAvanzado.TabStop = true;
            rbAvanzado.Text = "Avanzado";
            rbAvanzado.UseVisualStyleBackColor = true;
            // 
            // cboArea
            // 
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.FormattingEnabled = true;
            cboArea.Location = new Point(176, 107);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(309, 23);
            cboArea.TabIndex = 9;
            // 
            // dgvCursos
            // 
            dgvCursos.AllowUserToAddRows = false;
            dgvCursos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCursos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCursos.Location = new Point(101, 292);
            dgvCursos.Name = "dgvCursos";
            dgvCursos.ReadOnly = true;
            dgvCursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCursos.Size = new Size(549, 157);
            dgvCursos.TabIndex = 10;
            dgvCursos.CellContentClick += dgvCursos_CellContentClick;
            // 
            // grupDatos
            // 
            grupDatos.Controls.Add(cboDocente);
            grupDatos.Controls.Add(txtNombreCurso);
            grupDatos.Controls.Add(lblDocente);
            grupDatos.Controls.Add(lblArea);
            grupDatos.Controls.Add(lblNivel);
            grupDatos.Controls.Add(lblNombreCurso);
            grupDatos.Controls.Add(rbInicial);
            grupDatos.Controls.Add(rbIntermedio);
            grupDatos.Controls.Add(cboArea);
            grupDatos.Controls.Add(rbAvanzado);
            grupDatos.Location = new Point(35, 35);
            grupDatos.Name = "grupDatos";
            grupDatos.Size = new Size(551, 196);
            grupDatos.TabIndex = 11;
            grupDatos.TabStop = false;
            grupDatos.Text = "Datos del Curso";
            // 
            // cboDocente
            // 
            cboDocente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDocente.FormattingEnabled = true;
            cboDocente.Location = new Point(176, 149);
            cboDocente.Name = "cboDocente";
            cboDocente.Size = new Size(309, 23);
            cboDocente.TabIndex = 15;
            // 
            // txtNombreCurso
            // 
            txtNombreCurso.CharacterCasing = CharacterCasing.Upper;
            txtNombreCurso.Location = new Point(176, 27);
            txtNombreCurso.MaxLength = 100;
            txtNombreCurso.Name = "txtNombreCurso";
            txtNombreCurso.Size = new Size(309, 23);
            txtNombreCurso.TabIndex = 14;
            // 
            // lblDocente
            // 
            lblDocente.AutoSize = true;
            lblDocente.Location = new Point(7, 157);
            lblDocente.Name = "lblDocente";
            lblDocente.Size = new Size(54, 15);
            lblDocente.TabIndex = 13;
            lblDocente.Text = "Docente:";
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(7, 107);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(34, 15);
            lblArea.TabIndex = 12;
            lblArea.Text = "Area:";
            // 
            // lblNivel
            // 
            lblNivel.AutoSize = true;
            lblNivel.Location = new Point(7, 69);
            lblNivel.Name = "lblNivel";
            lblNivel.Size = new Size(37, 15);
            lblNivel.TabIndex = 11;
            lblNivel.Text = "Nivel:";
            // 
            // lblNombreCurso
            // 
            lblNombreCurso.AutoSize = true;
            lblNombreCurso.Location = new Point(7, 30);
            lblNombreCurso.Name = "lblNombreCurso";
            lblNombreCurso.Size = new Size(102, 15);
            lblNombreCurso.TabIndex = 10;
            lblNombreCurso.Text = "Nombre del curso";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(201, 247);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(319, 23);
            txtBuscar.TabIndex = 12;
            // 
            // groupOpciones
            // 
            groupOpciones.Controls.Add(btnCancelar);
            groupOpciones.Controls.Add(btnNuevo);
            groupOpciones.Controls.Add(btnGuardar);
            groupOpciones.Controls.Add(btnActualizar);
            groupOpciones.Controls.Add(btnEliminar);
            groupOpciones.Location = new Point(603, 35);
            groupOpciones.Name = "groupOpciones";
            groupOpciones.Size = new Size(157, 196);
            groupOpciones.TabIndex = 13;
            groupOpciones.TabStop = false;
            groupOpciones.Enter += groupBox1_Enter;
            // 
            // btnCancelar
            // 
            btnCancelar.Enabled = false;
            btnCancelar.Location = new Point(47, 144);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(128, 255);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(42, 15);
            lblBuscar.TabIndex = 14;
            lblBuscar.Text = "Buscar";
            // 
            // lblCrudCursos
            // 
            lblCrudCursos.AutoSize = true;
            lblCrudCursos.ForeColor = Color.FromArgb(0, 0, 192);
            lblCrudCursos.Location = new Point(327, 9);
            lblCrudCursos.Name = "lblCrudCursos";
            lblCrudCursos.Size = new Size(102, 15);
            lblCrudCursos.TabIndex = 15;
            lblCrudCursos.Text = "CRUD DE CURSOS";
            lblCrudCursos.Click += lblCrudCursos_Click;
            // 
            // frmCursos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCrudCursos);
            Controls.Add(lblBuscar);
            Controls.Add(groupOpciones);
            Controls.Add(txtBuscar);
            Controls.Add(grupDatos);
            Controls.Add(dgvCursos);
            Name = "frmCursos";
            Text = "CRUD CURSOS";
            Load += frmCursos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCursos).EndInit();
            grupDatos.ResumeLayout(false);
            grupDatos.PerformLayout();
            groupOpciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private TextBox txtNombreCurso;
        private GroupBox groupOpciones;
        private Button btnCancelar;
        private ComboBox cboDocente;
        private Label lblBuscar;
        private Label lblCrudCursos;
        private RadioButton rbInicial;
        private RadioButton rbIntermedio;
        private RadioButton rbAvanzado;
        private ComboBox comboBox1;
        private ComboBox cboArea;
        private DataGridView dgvCursos;
        private GroupBox grupDatos;
        private Label lblNombreCurso;
        private Label lblDocente;
        private Label lblArea;
        private Label lblNivel;
        private TextBox txtBuscar;
        private TextBox txtNombreCursos;
    }
}