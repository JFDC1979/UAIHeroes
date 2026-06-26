using Entity;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BLL;

namespace _1erParcial
{
    public partial class Form1 : Form
    {
        private ClaseBLL claseBLL = new ClaseBLL();
        private PersonajeBLL personajeBLL = new PersonajeBLL();
        private List<Personaje> personajesBorrador = new List<Personaje>();

        public Form1()
        {
            InitializeComponent();

            btnGuardar.Click += btnGuardar_Click;
            btnListar.Click += btnListar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnModificarNivel.Click += btnModificarNivel_Click;
            btnAgregarBorrador.Click += btnAgregarBorrador_Click;
            btnGuardarBorrador.Click += btnGuardarBorrador_Click;
            btnLimpiarBorrador.Click += btnLimpiarBorrador_Click;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CargarClases();
                CargarPersonajes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al iniciar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarClases()
        {
            List<Clase> clases = claseBLL.Listar();

            cmbClase.DataSource = clases;
            cmbClase.DisplayMember = "Descripcion";
            cmbClase.ValueMember = "IdClase";
            cmbClase.SelectedIndex = -1;
        }

        private void CargarPersonajes()
        {
            dgvPersonajes.DataSource = null;
            dgvPersonajes.DataSource = personajeBLL.Listar();

            if (dgvPersonajes.Columns["Clase"] != null)
            {
                dgvPersonajes.Columns["Clase"].HeaderText = "Clase";
            }

            if (dgvPersonajes.Columns["IdPersonaje"] != null)
            {
                dgvPersonajes.Columns["IdPersonaje"].HeaderText = "ID";
            }

            if (dgvPersonajes.Columns["PuntosVida"] != null)
            {
                dgvPersonajes.Columns["PuntosVida"].HeaderText = "Puntos de vida";
            }

            if (dgvPersonajes.Columns["FechaCreacion"] != null)
            {
                dgvPersonajes.Columns["FechaCreacion"].HeaderText = "Fecha creación";
            }
        }

        // metodo para crear personajes desde los campos
        private Personaje CrearPersonajeDesdeFormulario()
        {
            Personaje personaje = new Personaje();

            personaje.Clase = (Clase)cmbClase.SelectedItem;
            personaje.Nombre = txtNombre.Text.Trim();
            personaje.Nivel = Convert.ToInt32(txtNivel.Text);
            personaje.PuntosVida = Convert.ToInt32(txtPuntosVida.Text);
            personaje.Fuerza = Convert.ToInt32(txtFuerza.Text);
            personaje.Agilidad = Convert.ToInt32(txtAgilidad.Text);

            return personaje;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Personaje personaje = CrearPersonajeDesdeFormulario();

                personajeBLL.Insertar(personaje);

                MessageBox.Show("Personaje guardado", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                CargarPersonajes();
            }
            catch (FormatException)
            {
                MessageBox.Show("Nivel, puntos de vida, fuerza y agilidad deben ser numeros", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                CargarPersonajes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int idPersonaje = Convert.ToInt32(txtIdPersonaje.Text);

                personajeBLL.Eliminar(idPersonaje);

                MessageBox.Show("Personaje eliminado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtIdPersonaje.Clear();
                CargarPersonajes();
            }
            catch (FormatException)
            {
                MessageBox.Show("Debe ingresar un ID valid", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificarNivel_Click(object sender, EventArgs e)
        {
            try
            {
                int idPersonaje = Convert.ToInt32(txtIdPersonaje.Text);
                int nuevoNivel = Convert.ToInt32(txtNuevoNivel.Text);

                personajeBLL.ModificarNivel(idPersonaje, nuevoNivel);

                MessageBox.Show("Nivel modificado", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtIdPersonaje.Clear();
                txtNuevoNivel.Clear();
                CargarPersonajes();
            }
            catch (FormatException)
            {
                MessageBox.Show("Debe ingresar ID y nuevo nivel con un numero", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo modificar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimpiarCampos()
        {
            cmbClase.SelectedIndex = -1;
            txtNombre.Clear();
            txtNivel.Clear();
            txtPuntosVida.Clear();
            txtFuerza.Clear();
            txtAgilidad.Clear();
        }

        private void btnAgregarBorrador_Click(object sender, EventArgs e)
        {
            try
            {
                Personaje personaje = CrearPersonajeDesdeFormulario();

                personajeBLL.ValidarParaBorrador(personaje);

                personajesBorrador.Add(personaje);

                MessageBox.Show("Personaje agregado al borrador", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                CargarBorrador();
            }
            catch (FormatException)
            {
                MessageBox.Show("Nivel, puntos de vida, fuerza y agilidad deben ser numeros", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al agregar al borrador", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarBorrador_Click(object sender, EventArgs e)
        {
            try
            {
                personajeBLL.InsertarBorrador(personajesBorrador);

                MessageBox.Show("Borrador guardado en trnasaccion", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                personajesBorrador.Clear();

                CargarBorrador();
                CargarPersonajes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al guardar borrador", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarBorrador_Click(object sender, EventArgs e)
        {
            personajesBorrador.Clear();
            CargarBorrador();

            MessageBox.Show("Borrador limpiado", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CargarBorrador()
        {
            dgvBorrador.DataSource = null;
            dgvBorrador.DataSource = personajesBorrador;

            if (dgvBorrador.Columns["IdPersonaje"] != null)
            {
                dgvBorrador.Columns["IdPersonaje"].Visible = false;
            }

            if (dgvBorrador.Columns["Clase"] != null)
            {
                dgvBorrador.Columns["Clase"].HeaderText = "Clase";
            }

            if (dgvBorrador.Columns["PuntosVida"] != null)
            {
                dgvBorrador.Columns["PuntosVida"].HeaderText = "Puntos de vida";
            }

            if (dgvBorrador.Columns["FechaCreacion"] != null)
            {
                dgvBorrador.Columns["FechaCreacion"].HeaderText = "Fecha creación";
            }
        }
    }
}
