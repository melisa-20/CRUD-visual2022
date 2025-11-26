namespace CRUD_MELI2
{
    partial class frmEstudiante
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
            dgvDocentes = new DataGridView();
            lblMantnimiento = new Label();
            txtEspecialidad = new TextBox();
            txtTelefono = new TextBox();
            txtApellido = new TextBox();
            txtDNI = new TextBox();
            txtNombre = new TextBox();
            btnCancelar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDocentes).BeginInit();
            SuspendLayout();
            // 
            // dgvDocentes
            // 
            dgvDocentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDocentes.Location = new Point(183, 241);
            dgvDocentes.Name = "dgvDocentes";
            dgvDocentes.Size = new Size(589, 163);
            dgvDocentes.TabIndex = 25;
            dgvDocentes.CellContentClick += dgvDocentes_CellContentClick;
            // 
            // lblMantnimiento
            // 
            lblMantnimiento.AutoSize = true;
            lblMantnimiento.Location = new Point(255, 46);
            lblMantnimiento.Name = "lblMantnimiento";
            lblMantnimiento.Size = new Size(246, 15);
            lblMantnimiento.TabIndex = 24;
            lblMantnimiento.Text = "MENTENIMIENTO DE TABLA DE ESTUDIANTES\r\n";
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.Location = new Point(399, 128);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.PlaceholderText = "ingrese especialidad";
            txtEspecialidad.Size = new Size(154, 23);
            txtEspecialidad.TabIndex = 23;
            txtEspecialidad.TextChanged += txtEspecialidad_TextChanged_1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(255, 152);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "ingrese telefono";
            txtTelefono.Size = new Size(119, 23);
            txtTelefono.TabIndex = 22;
            txtTelefono.TextChanged += txtTelefono_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(255, 103);
            txtApellido.Name = "txtApellido";
            txtApellido.PlaceholderText = "ingrese apellido";
            txtApellido.Size = new Size(119, 23);
            txtApellido.TabIndex = 21;
            txtApellido.TextChanged += txtApellido_TextChanged_1;
            txtApellido.KeyPress += txtApellido_KeyPress;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(87, 152);
            txtDNI.Name = "txtDNI";
            txtDNI.PlaceholderText = "ingrese DNI";
            txtDNI.Size = new Size(128, 23);
            txtDNI.TabIndex = 20;
            txtDNI.TextChanged += txtDNI_TextChanged;
            txtDNI.KeyPress += txtDNI_KeyPress;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(87, 103);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "ingrese nombre";
            txtNombre.Size = new Size(128, 23);
            txtNombre.TabIndex = 19;
            txtNombre.TextChanged += txtNombre_TextChanged_1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(29, 368);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 18;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(29, 339);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(29, 309);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 16;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click_1;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(29, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(29, 251);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 14;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click_1;
            // 
            // frmEstudiante
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvDocentes);
            Controls.Add(lblMantnimiento);
            Controls.Add(txtEspecialidad);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtDNI);
            Controls.Add(txtNombre);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Name = "frmEstudiante";
            Text = "CRUD ESTUDIANTES";
            Load += frmEstudiante_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDocentes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDocentes;
        private Label lblMantnimiento;
        private TextBox txtEspecialidad;
        private TextBox txtTelefono;
        private TextBox txtApellido;
        private TextBox txtDNI;
        private TextBox txtNombre;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnGuardar;
        private Button btnNuevo;
    }
}