using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using TallerMecanicoApp.Repositories;
using System.Windows.Forms;
using TallerMecanicoApp.Helpers;

namespace TallerMecanicoApp
{
    public partial class UC_Vehiculos : UserControl
    {
        private readonly VehiculosRepository repositorio = new();
        internal event EventHandler? DatosModificados;
       

        private Label lblTitulo;
        private TextBox txtBuscarVehiculo;
        private Button btnNuevoVehiculo;
        private DataGridView dgvVehiculos;

        public UC_Vehiculos()
        {
            InitializeComponent();
            ConstruirInterfazVehiculos();
            CargarVehiculos("");
        }

        // =========================================================================
        // DISEÑO PROGRAMÁTICO DE LA VISTA DE VEHÍCULOS
        // =========================================================================
        private void ConstruirInterfazVehiculos()
        {
            // Configuración base del UserControl
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

            // TÍTULO DE LA SECCIÓN
            lblTitulo = new Label();
            lblTitulo.Text = "🚗 Base de Datos de Vehículos";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // BUSCADOR , no se si quitarlo
            txtBuscarVehiculo = new TextBox();
            txtBuscarVehiculo.Location = new Point(30, 75);
            txtBuscarVehiculo.Size = new Size(350, 30);
            txtBuscarVehiculo.Font = new Font("Segoe UI", 11);
            txtBuscarVehiculo.PlaceholderText = "🔎 Buscar por Placa, VIN, Marca o Dueño...";
            txtBuscarVehiculo.TextChanged += TxtBuscarVehiculo_TextChanged;
            this.Controls.Add(txtBuscarVehiculo);

            // BOTÓN DE NUEVO VEHÍCULO
            btnNuevoVehiculo = new Button();
            btnNuevoVehiculo.Text = "+ NUEVO VEHÍCULO";
            btnNuevoVehiculo.Location = new Point(this.Width - 210, 70);
            btnNuevoVehiculo.Size = new Size(180, 40);
            btnNuevoVehiculo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoVehiculo.BackColor = Color.FromArgb(40, 167, 69); // Verde éxito distintivo para autos
            btnNuevoVehiculo.ForeColor = Color.White;
            btnNuevoVehiculo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoVehiculo.FlatStyle = FlatStyle.Flat;
            btnNuevoVehiculo.Cursor = Cursors.Hand;
            btnNuevoVehiculo.Click += BtnNuevoVehiculo_Click;
            this.Controls.Add(btnNuevoVehiculo);

            // TABLA DE VEHÍCULOS (DATAGRIDVIEW)
            dgvVehiculos = new DataGridView();
            dgvVehiculos.Location = new Point(30, 135);
            dgvVehiculos.Size = new Size(this.Width - 60, this.Height - 165);
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVehiculos.BackgroundColor = Color.White;
            DataGridViewHelper.Configurar(dgvVehiculos, ("Dueño", 150, 100f));
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(dgvVehiculos);
        }

        // =========================================================================
        // LÓGICA DE BASE DE DATOS Y EVENTOS
        // =========================================================================

        private void CargarVehiculos(string filtro)
        {
            try
            {
                dgvVehiculos.DataSource = repositorio.Buscar(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los vehículos: " + ex.Message, "Error de Conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Evento que filtra la tabla en tiempo real conforme el usuario escribe
        private void TxtBuscarVehiculo_TextChanged(object sender, EventArgs e)
        {
            CargarVehiculos(txtBuscarVehiculo.Text.Trim());
        }

        // Evento del botón para registrar un nuevo vehículo
        private void BtnNuevoVehiculo_Click(object sender, EventArgs e)
        {
            using (FrmRegistroExpress frm = new FrmRegistroExpress())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DatosModificados?.Invoke(this, EventArgs.Empty);
                    // Si el usuario guardó con éxito, recargamos la tabla de vehículos
                    // para que el nuevo auto aparezca inmediatamente en pantalla
                    CargarVehiculos("");
                }
            }
        }
    }
}
