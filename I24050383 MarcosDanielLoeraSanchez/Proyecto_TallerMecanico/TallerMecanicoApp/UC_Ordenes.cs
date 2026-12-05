using System.Data;
using TallerMecanicoApp.Repositories;
using TallerMecanicoApp.Helpers;

namespace TallerMecanicoApp
{
    public partial class UC_Ordenes : UserControl
    {
        private readonly OrdenRepository repositorio = new();
        private readonly TextBox txtBuscarOrden = new();
        private readonly Button btnAbrirDetalle = new();
        private readonly DataGridView dgvOrdenes = new();

        public UC_Ordenes()
        {
            InitializeComponent();
            ConstruirInterfazOrdenes();
            CargarOrdenes();
        }

        private void ConstruirInterfazOrdenes()
        {
            Size = new Size(1060, 650);
            BackColor = Color.FromArgb(240, 243, 246);

            var lblTitulo = new Label
            {
                Text = "📝 Gestión de Órdenes de Servicio",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 35, 45),
                Location = new Point(30, 25),
                AutoSize = true
            };

            txtBuscarOrden.Location = new Point(30, 75);
            txtBuscarOrden.Size = new Size(350, 30);
            txtBuscarOrden.Font = new Font("Segoe UI", 11);
            txtBuscarOrden.PlaceholderText = "🔎 Buscar por Placa, Cliente o Estado...";
            txtBuscarOrden.TextChanged += (_, _) => CargarOrdenes();

            btnAbrirDetalle.Text = "Abrir detalle";
            btnAbrirDetalle.Location = new Point(395, 73);
            btnAbrirDetalle.Size = new Size(125, 32);
            btnAbrirDetalle.Enabled = false;
            btnAbrirDetalle.Click += (_, _) => AbrirDetalle(dgvOrdenes.CurrentRow);

            dgvOrdenes.Location = new Point(30, 135);
            dgvOrdenes.Size = new Size(Width - 60, Height - 165);
            dgvOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrdenes.BackgroundColor = Color.White;
            DataGridViewHelper.Configurar(dgvOrdenes,
                ("Cliente", 120, 35f), ("Falla Reportada", 175, 65f));
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.MultiSelect = false;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.SelectionChanged += (_, _) => btnAbrirDetalle.Enabled = dgvOrdenes.CurrentRow is not null;
            dgvOrdenes.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvOrdenes.Rows.Count)
                {
                    AbrirDetalle(dgvOrdenes.Rows[e.RowIndex]);
                }
            };
            dgvOrdenes.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && dgvOrdenes.CurrentRow is DataGridViewRow fila)
                {
                    e.SuppressKeyPress = true;
                    AbrirDetalle(fila);
                }
            };

            Controls.AddRange([lblTitulo, txtBuscarOrden, btnAbrirDetalle, dgvOrdenes]);
        }

        internal void CargarOrdenes()
        {
            try
            {
                dgvOrdenes.DataSource = repositorio.Buscar(txtBuscarOrden.Text);
                btnAbrirDetalle.Enabled = dgvOrdenes.CurrentRow is not null;
            }
            catch (Exception ex)
            {
                dgvOrdenes.DataSource = null;
                btnAbrirDetalle.Enabled = false;
                MessageBox.Show("Error al cargar las órdenes de servicio: " + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AbrirDetalle(DataGridViewRow? fila)
        {
            if (fila?.DataBoundItem is not DataRowView datos || datos["Nº Orden"] is not int ordenId)
            {
                return;
            }

            using var detalle = new FrmDetalleOrden(ordenId);
            detalle.ShowDialog(this);
            if (detalle.HayCambios)
            {
                CargarOrdenes();
            }
        }
    }
}
