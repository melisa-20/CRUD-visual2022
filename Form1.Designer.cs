namespace CRUD_MELI2
{
    partial class frmDocente
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            txtNombre = new TextBox();
            txtDNI = new TextBox();
            txtApellido = new TextBox();
            txtTelefono = new TextBox();
            txtEspecialidad = new TextBox();
            lblMantnimiento = new Label();
            dgvDocentes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDocentes).BeginInit();
            SuspendLayout();
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(36, 214);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(36, 243);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(36, 272);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(36, 302);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(36, 331);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(94, 66);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "ingrese nombre";
            txtNombre.Size = new Size(128, 23);
            txtNombre.TabIndex = 5;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(94, 115);
            txtDNI.Name = "txtDNI";
            txtDNI.PlaceholderText = "ingrese DNI";
            txtDNI.Size = new Size(128, 23);
            txtDNI.TabIndex = 6;
            txtDNI.TextChanged += txtDNI_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(262, 66);
            txtApellido.Name = "txtApellido";
            txtApellido.PlaceholderText = "ingrese apellido";
            txtApellido.Size = new Size(119, 23);
            txtApellido.TabIndex = 7;
            txtApellido.TextChanged += txtApellido_TextChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(262, 115);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "ingrese telefono";
            txtTelefono.Size = new Size(119, 23);
            txtTelefono.TabIndex = 8;
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.Location = new Point(406, 91);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.PlaceholderText = "ingrese especialidad";
            txtEspecialidad.Size = new Size(154, 23);
            txtEspecialidad.TabIndex = 9;
            txtEspecialidad.TextChanged += txtEspecialidad_TextChanged;
            // 
            // lblMantnimiento
            // 
            lblMantnimiento.AutoSize = true;
            lblMantnimiento.Location = new Point(262, 9);
            lblMantnimiento.Name = "lblMantnimiento";
            lblMantnimiento.Size = new Size(232, 15);
            lblMantnimiento.TabIndex = 12;
            lblMantnimiento.Text = "MENTENIMIENTO DE TABLA DE DOCENTES";
            // 
            // dgvDocentes
            // 
            dgvDocentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDocentes.Location = new Point(190, 204);
            dgvDocentes.Name = "dgvDocentes";
            dgvDocentes.Size = new Size(589, 163);
            dgvDocentes.TabIndex = 13;
            dgvDocentes.CellContentClick += dgvDocentes_CellContentClick;
            // 
            // frmDocente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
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
            Name = "frmDocente";
            Text = "CRUD DOCENTES";
            Load += frmDocente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDocentes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnCancelar;
        private TextBox txtNombre;
        private TextBox txtDNI;
        private TextBox txtApellido;
        private TextBox txtTelefono;
        private TextBox txtEspecialidad;
        private Label lblMantnimiento;
        private DataGridView dgvDocentes;
    }
}
