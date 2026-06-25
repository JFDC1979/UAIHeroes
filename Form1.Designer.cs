namespace _1erParcial
{
    partial class Form1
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
            cmbClase = new ComboBox();
            lblClase = new Label();
            lblNombre = new Label();
            lblNivel = new Label();
            lblPuntosdeVida = new Label();
            lblFuerza = new Label();
            lblAgilidad = new Label();
            txtNombre = new TextBox();
            txtNivel = new TextBox();
            txtPuntosVida = new TextBox();
            txtFuerza = new TextBox();
            txtAgilidad = new TextBox();
            txtIdPersonaje = new TextBox();
            txtNuevoNivel = new TextBox();
            btnGuardar = new Button();
            btnListar = new Button();
            lblIDPersonaje = new Label();
            lblNuevoNivel = new Label();
            btnEliminar = new Button();
            btnModificarNivel = new Button();
            dgvPersonajes = new DataGridView();
            grpbDefinicion = new GroupBox();
            btnLimpiarBorrador = new Button();
            btnGuardarBorrador = new Button();
            btnAgregarBorrador = new Button();
            grpbModfica = new GroupBox();
            dgvBorrador = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPersonajes).BeginInit();
            grpbDefinicion.SuspendLayout();
            grpbModfica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrador).BeginInit();
            SuspendLayout();
            // 
            // cmbClase
            // 
            cmbClase.FormattingEnabled = true;
            cmbClase.Location = new Point(125, 29);
            cmbClase.Name = "cmbClase";
            cmbClase.Size = new Size(284, 23);
            cmbClase.TabIndex = 0;
            // 
            // lblClase
            // 
            lblClase.AutoSize = true;
            lblClase.Location = new Point(23, 32);
            lblClase.Name = "lblClase";
            lblClase.Size = new Size(35, 15);
            lblClase.TabIndex = 1;
            lblClase.Text = "Clase";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 61);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblNivel
            // 
            lblNivel.AutoSize = true;
            lblNivel.Location = new Point(24, 90);
            lblNivel.Name = "lblNivel";
            lblNivel.Size = new Size(34, 15);
            lblNivel.TabIndex = 3;
            lblNivel.Text = "Nivel";
            // 
            // lblPuntosdeVida
            // 
            lblPuntosdeVida.AutoSize = true;
            lblPuntosdeVida.Location = new Point(24, 119);
            lblPuntosdeVida.Name = "lblPuntosdeVida";
            lblPuntosdeVida.Size = new Size(85, 15);
            lblPuntosdeVida.TabIndex = 4;
            lblPuntosdeVida.Text = "Puntos de vida";
            // 
            // lblFuerza
            // 
            lblFuerza.AutoSize = true;
            lblFuerza.Location = new Point(24, 148);
            lblFuerza.Name = "lblFuerza";
            lblFuerza.Size = new Size(41, 15);
            lblFuerza.TabIndex = 5;
            lblFuerza.Text = "Fuerza";
            // 
            // lblAgilidad
            // 
            lblAgilidad.AutoSize = true;
            lblAgilidad.Location = new Point(24, 177);
            lblAgilidad.Name = "lblAgilidad";
            lblAgilidad.Size = new Size(51, 15);
            lblAgilidad.TabIndex = 6;
            lblAgilidad.Text = "Agilidad";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(125, 58);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(284, 23);
            txtNombre.TabIndex = 7;
            // 
            // txtNivel
            // 
            txtNivel.Location = new Point(125, 87);
            txtNivel.Name = "txtNivel";
            txtNivel.Size = new Size(284, 23);
            txtNivel.TabIndex = 8;
            // 
            // txtPuntosVida
            // 
            txtPuntosVida.Location = new Point(125, 116);
            txtPuntosVida.Name = "txtPuntosVida";
            txtPuntosVida.Size = new Size(284, 23);
            txtPuntosVida.TabIndex = 9;
            // 
            // txtFuerza
            // 
            txtFuerza.Location = new Point(125, 145);
            txtFuerza.Name = "txtFuerza";
            txtFuerza.Size = new Size(284, 23);
            txtFuerza.TabIndex = 10;
            // 
            // txtAgilidad
            // 
            txtAgilidad.Location = new Point(125, 174);
            txtAgilidad.Name = "txtAgilidad";
            txtAgilidad.Size = new Size(284, 23);
            txtAgilidad.TabIndex = 11;
            // 
            // txtIdPersonaje
            // 
            txtIdPersonaje.Location = new Point(161, 68);
            txtIdPersonaje.Name = "txtIdPersonaje";
            txtIdPersonaje.Size = new Size(284, 23);
            txtIdPersonaje.TabIndex = 12;
            // 
            // txtNuevoNivel
            // 
            txtNuevoNivel.Location = new Point(161, 100);
            txtNuevoNivel.Name = "txtNuevoNivel";
            txtNuevoNivel.Size = new Size(284, 23);
            txtNuevoNivel.TabIndex = 13;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(50, 243);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 28);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar personaje";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(326, 243);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(135, 28);
            btnListar.TabIndex = 15;
            btnListar.Text = "Listar personajes";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // lblIDPersonaje
            // 
            lblIDPersonaje.AutoSize = true;
            lblIDPersonaje.Location = new Point(33, 71);
            lblIDPersonaje.Name = "lblIDPersonaje";
            lblIDPersonaje.Size = new Size(91, 15);
            lblIDPersonaje.TabIndex = 16;
            lblIDPersonaje.Text = "ID del personaje";
            // 
            // lblNuevoNivel
            // 
            lblNuevoNivel.AutoSize = true;
            lblNuevoNivel.Location = new Point(33, 103);
            lblNuevoNivel.Name = "lblNuevoNivel";
            lblNuevoNivel.Size = new Size(66, 15);
            lblNuevoNivel.TabIndex = 17;
            lblNuevoNivel.Text = "Nievo nivel";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(69, 169);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(135, 28);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar por ID";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificarNivel
            // 
            btnModificarNivel.Location = new Point(254, 169);
            btnModificarNivel.Name = "btnModificarNivel";
            btnModificarNivel.Size = new Size(135, 28);
            btnModificarNivel.TabIndex = 19;
            btnModificarNivel.Text = "Modificar nivel";
            btnModificarNivel.UseVisualStyleBackColor = true;
            btnModificarNivel.Click += btnModificarNivel_Click;
            // 
            // dgvPersonajes
            // 
            dgvPersonajes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonajes.Location = new Point(26, 396);
            dgvPersonajes.Name = "dgvPersonajes";
            dgvPersonajes.ReadOnly = true;
            dgvPersonajes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonajes.Size = new Size(1030, 229);
            dgvPersonajes.TabIndex = 20;
            // 
            // grpbDefinicion
            // 
            grpbDefinicion.Controls.Add(btnLimpiarBorrador);
            grpbDefinicion.Controls.Add(btnGuardarBorrador);
            grpbDefinicion.Controls.Add(btnAgregarBorrador);
            grpbDefinicion.Controls.Add(cmbClase);
            grpbDefinicion.Controls.Add(lblClase);
            grpbDefinicion.Controls.Add(lblNombre);
            grpbDefinicion.Controls.Add(lblNivel);
            grpbDefinicion.Controls.Add(lblPuntosdeVida);
            grpbDefinicion.Controls.Add(lblFuerza);
            grpbDefinicion.Controls.Add(btnListar);
            grpbDefinicion.Controls.Add(lblAgilidad);
            grpbDefinicion.Controls.Add(btnGuardar);
            grpbDefinicion.Controls.Add(txtNombre);
            grpbDefinicion.Controls.Add(txtNivel);
            grpbDefinicion.Controls.Add(txtPuntosVida);
            grpbDefinicion.Controls.Add(txtAgilidad);
            grpbDefinicion.Controls.Add(txtFuerza);
            grpbDefinicion.Location = new Point(26, 12);
            grpbDefinicion.Name = "grpbDefinicion";
            grpbDefinicion.Size = new Size(521, 281);
            grpbDefinicion.TabIndex = 21;
            grpbDefinicion.TabStop = false;
            // 
            // btnLimpiarBorrador
            // 
            btnLimpiarBorrador.Location = new Point(367, 209);
            btnLimpiarBorrador.Name = "btnLimpiarBorrador";
            btnLimpiarBorrador.Size = new Size(135, 28);
            btnLimpiarBorrador.TabIndex = 18;
            btnLimpiarBorrador.Text = "Limpia borrador";
            btnLimpiarBorrador.UseVisualStyleBackColor = true;
            btnLimpiarBorrador.Click += btnLimpiarBorrador_Click;
            // 
            // btnGuardarBorrador
            // 
            btnGuardarBorrador.Location = new Point(182, 209);
            btnGuardarBorrador.Name = "btnGuardarBorrador";
            btnGuardarBorrador.Size = new Size(135, 28);
            btnGuardarBorrador.TabIndex = 17;
            btnGuardarBorrador.Text = "Guardar borrador";
            btnGuardarBorrador.UseVisualStyleBackColor = true;
            btnGuardarBorrador.Click += btnGuardarBorrador_Click;
            // 
            // btnAgregarBorrador
            // 
            btnAgregarBorrador.Location = new Point(6, 209);
            btnAgregarBorrador.Name = "btnAgregarBorrador";
            btnAgregarBorrador.Size = new Size(135, 28);
            btnAgregarBorrador.TabIndex = 16;
            btnAgregarBorrador.Text = "Agrega borrador";
            btnAgregarBorrador.UseVisualStyleBackColor = true;
            btnAgregarBorrador.Click += btnAgregarBorrador_Click;
            // 
            // grpbModfica
            // 
            grpbModfica.Controls.Add(btnModificarNivel);
            grpbModfica.Controls.Add(txtIdPersonaje);
            grpbModfica.Controls.Add(txtNuevoNivel);
            grpbModfica.Controls.Add(lblIDPersonaje);
            grpbModfica.Controls.Add(btnEliminar);
            grpbModfica.Controls.Add(lblNuevoNivel);
            grpbModfica.Location = new Point(572, 12);
            grpbModfica.Name = "grpbModfica";
            grpbModfica.Size = new Size(484, 281);
            grpbModfica.TabIndex = 22;
            grpbModfica.TabStop = false;
            // 
            // dgvBorrador
            // 
            dgvBorrador.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrador.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrador.Location = new Point(26, 302);
            dgvBorrador.Name = "dgvBorrador";
            dgvBorrador.ReadOnly = true;
            dgvBorrador.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrador.Size = new Size(1030, 78);
            dgvBorrador.TabIndex = 23;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1108, 630);
            Controls.Add(dgvBorrador);
            Controls.Add(grpbModfica);
            Controls.Add(grpbDefinicion);
            Controls.Add(dgvPersonajes);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersonajes).EndInit();
            grpbDefinicion.ResumeLayout(false);
            grpbDefinicion.PerformLayout();
            grpbModfica.ResumeLayout(false);
            grpbModfica.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrador).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbClase;
        private Label lblClase;
        private Label lblNombre;
        private Label lblNivel;
        private Label lblPuntosdeVida;
        private Label lblFuerza;
        private Label lblAgilidad;
        private TextBox txtNombre;
        private TextBox txtNivel;
        private TextBox txtPuntosVida;
        private TextBox txtFuerza;
        private TextBox txtAgilidad;
        private TextBox txtIdPersonaje;
        private TextBox txtNuevoNivel;
        private Button btnGuardar;
        private Button btnListar;
        private Label lblIDPersonaje;
        private Label lblNuevoNivel;
        private Button btnEliminar;
        private Button btnModificarNivel;
        private DataGridView dgvPersonajes;
        private GroupBox grpbDefinicion;
        private GroupBox grpbModfica;
        private Button btnLimpiarBorrador;
        private Button btnGuardarBorrador;
        private Button btnAgregarBorrador;
        private DataGridView dgvBorrador;
    }
}
