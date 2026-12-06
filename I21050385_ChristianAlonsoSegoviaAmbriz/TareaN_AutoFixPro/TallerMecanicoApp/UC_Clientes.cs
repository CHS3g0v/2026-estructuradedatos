using TallerMecanicoApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TallerMecanicoApp.Helpers;

namespace TallerMecanicoApp
{
    public partial class UC_Clientes : UserControl
    {
        private readonly ClientesRepository repositorio = new();
        internal event EventHandler? DatosModificados;
        private Label lblTitulo;
        private TextBox txtBuscarCliente;
        private Button btnNuevoCliente;
        private DataGridView dgvClientes;

        public UC_Clientes()
        {
            InitializeComponent();
            ConstruirInterfazClientes();
            CargarClientes("");
        }

       
        //DISEÑO DE LA INTERFAZ (APARTADO CLIENTES)
        private void ConstruirInterfazClientes()
        {
            // Configuración base del UserControl
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

            // TÍTULO DE LA SECCIÓN
            lblTitulo = new Label();
            lblTitulo.Text = "👥 Directorio de Clientes";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // BUSCADOR RÁPIDO
            txtBuscarCliente = new TextBox();
            txtBuscarCliente.Location = new Point(30, 75);
            txtBuscarCliente.Size = new Size(350, 30);
            txtBuscarCliente.Font = new Font("Segoe UI", 11);
            txtBuscarCliente.PlaceholderText = "🔎 Buscar por Nombre, Apellido o Teléfono...";
            txtBuscarCliente.TextChanged += TxtBuscarCliente_TextChanged;
            this.Controls.Add(txtBuscarCliente);

            // BOTÓN DE NUEVO CLIENTE (TALVEZ SE CAMBIE O REEMPLAZE POR EL VERDE DE NUEVA ENTRADA)
            btnNuevoCliente = new Button();
            btnNuevoCliente.Text = "+ NUEVO CLIENTE";
            // Anclado a la derecha superior del panel de contenido
            btnNuevoCliente.Location = new Point(this.Width - 210, 70);
            btnNuevoCliente.Size = new Size(180, 40);
            btnNuevoCliente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoCliente.BackColor = Color.FromArgb(0, 123, 255); // Azul mamalon
            btnNuevoCliente.ForeColor = Color.White;
            btnNuevoCliente.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoCliente.FlatStyle = FlatStyle.Flat;
            btnNuevoCliente.Cursor = Cursors.Hand;
            btnNuevoCliente.Click += BtnNuevoCliente_Click;
            this.Controls.Add(btnNuevoCliente);

            // TABLA DE CLIENTES (CREO SE PUEDE MEJORAR)
            dgvClientes = new DataGridView();
            dgvClientes.Location = new Point(30, 135);
            dgvClientes.Size = new Size(this.Width - 60, this.Height - 165);
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.BackgroundColor = Color.White;
            DataGridViewHelper.Configurar(dgvClientes,
                ("Nombre", 110, 22f), ("Apellido", 112, 23f), ("Correo Electrónico", 155, 23f), ("Dirección", 175, 32f));
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(dgvClientes);
        }

        

        private void CargarClientes(string filtro)
        {
            try
            {
                dgvClientes.DataSource = repositorio.Buscar(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los clientes: " + ex.Message, "Error de Conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Evento que se ejecuta en tiempo real mientras escriben en el buscador
        private void TxtBuscarCliente_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(txtBuscarCliente.Text.Trim());
        }

        // Evento del botón para registrar un nuevo cliente
        private void BtnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (FrmNuevoCliente frm = new FrmNuevoCliente())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DatosModificados?.Invoke(this, EventArgs.Empty);
                    // Recargamos la tabla de clientes para que aparezca el nuevo registro al instante
                    CargarClientes("");
                }
            }
        }


    }
}
