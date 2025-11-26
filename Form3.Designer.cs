namespace CRUD_MELI2
{
    partial class frmAlumnos
    {
        private const string V = "lblDireccion";
        private const string V1 = "lblMantnimiento";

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
            lblMantnimiento = new Label();
            txtTelefono = new TextBox();
            txtDNI = new TextBox();
            txtNombres = new TextBox();
            btnCancelar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            lblNombres = new Label();
            lblApellidos = new Label();
            lblDNI = new Label();
            lblTelefono = new Label();
            dgvAlumnos = new DataGridView();
            txtBuscar = new TextBox();
            lblBucar = new Label();
            dtpFechaNac = new DateTimePicker();
            lblFechaNacimiento = new Label();
            lblDireccion = new Label();
            txtApellidos = new TextBox();
            txtDireccion = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // lblMantnimiento
            // 
            lblMantnimiento.AutoSize = true;
            lblMantnimiento.Location = new Point(288, 29);
            lblMantnimiento.Name = "lblMantnimiento";
            lblMantnimiento.Size = new Size(98, 15);
            lblMantnimiento.TabIndex = 36;
            lblMantnimiento.Text = "CRUD ALUMNOS\r\n";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(104, 206);
            txtTelefono.MaxLength = 9;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(422, 23);
            txtTelefono.TabIndex = 34;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(104, 140);
            txtDNI.MaxLength = 8;
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(122, 23);
            txtDNI.TabIndex = 32;
            txtDNI.TextChanged += txtDNI_TextChanged;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(104, 74);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(422, 23);
            txtNombres.TabIndex = 31;
            txtNombres.TextChanged += txtNombres_TextChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(640, 239);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 30;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(640, 193);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 29;
            btnEliminar.Text = "&Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(640, 148);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 28;
            btnActualizar.Text = "&Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(640, 110);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 27;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(640, 74);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 26;
            btnNuevo.Text = "&Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(19, 78);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(65, 15);
            lblNombres.TabIndex = 38;
            lblNombres.Text = "NOMBRES:";
            lblNombres.Click += lblNombres_Click;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(19, 114);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(69, 15);
            lblApellidos.TabIndex = 39;
            lblApellidos.Text = "APELLIDOS:";
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(19, 148);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(30, 15);
            lblDNI.TabIndex = 40;
            lblDNI.Text = "DNI:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(17, 206);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(67, 15);
            lblTelefono.TabIndex = 41;
            lblTelefono.Text = "TELEFONO:";
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Location = new Point(104, 288);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.Size = new Size(631, 150);
            dgvAlumnos.TabIndex = 42;
            dgvAlumnos.CellContentClick += dgvAlumnos_CellContentClick;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(134, 259);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(338, 23);
            txtBuscar.TabIndex = 43;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBucar
            // 
            lblBucar.AutoSize = true;
            lblBucar.Location = new Point(12, 262);
            lblBucar.Name = "lblBucar";
            lblBucar.Size = new Size(108, 15);
            lblBucar.TabIndex = 44;
            lblBucar.Text = "BUSCAR ALUMNO:";
            // 
            // dtpFechaNac
            // 
            dtpFechaNac.Format = DateTimePickerFormat.Short;
            dtpFechaNac.Location = new Point(392, 140);
            dtpFechaNac.Name = "dtpFechaNac";
            dtpFechaNac.Size = new Size(134, 23);
            dtpFechaNac.TabIndex = 45;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(248, 140);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(138, 15);
            lblFechaNacimiento.TabIndex = 46;
            lblFechaNacimiento.Text = "FECHA DE NACIMIENTO:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(19, 179);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(68, 15);
            lblDireccion.TabIndex = 47;
            lblDireccion.Text = "DIRECCION\r\n";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(104, 106);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(422, 23);
            txtApellidos.TabIndex = 33;
            txtApellidos.TextChanged += txtApellidos_TextChanged;
            // 
            // txtDireccion
            // 
            txtDireccion.CharacterCasing = CharacterCasing.Upper;
            txtDireccion.Location = new Point(104, 176);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(422, 23);
            txtDireccion.TabIndex = 48;
            txtDireccion.TextChanged += txtDireccion_TextChanged;
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(dtpFechaNac);
            Controls.Add(lblBucar);
            Controls.Add(txtBuscar);
            Controls.Add(dgvAlumnos);
            Controls.Add(lblTelefono);
            Controls.Add(lblDNI);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombres);
            Controls.Add(lblMantnimiento);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellidos);
            Controls.Add(txtDNI);
            Controls.Add(txtNombres);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            ForeColor = SystemColors.ControlText;
            Name = "frmAlumnos";
            Text = "CRUD ALUMNOS";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblMantnimiento;
        private TextBox txtTelefono;
        private TextBox txtDNI;
        private TextBox txtNombres;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnGuardar;
        private Button btnNuevo;
        private Label lblNombres;
        private Label lblApellidos;
        private Label lblDNI;
        private Label lblTelefono;
        private DataGridView dgvAlumnos;
        private TextBox txtBuscar;
        private Label lblBucar;
        private DateTimePicker dtpFechaNac;
        private Label lblFechaNacimiento;
        private Label lblDireccion;
        private TextBox txtApellidos;
        private TextBox txtDireccion;
    }
}