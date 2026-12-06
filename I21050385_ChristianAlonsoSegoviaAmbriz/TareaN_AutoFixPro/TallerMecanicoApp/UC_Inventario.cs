using System.Data;
using TallerMecanicoApp.Helpers;
using TallerMecanicoApp.Models;
using TallerMecanicoApp.Repositories;

namespace TallerMecanicoApp
{
    public partial class UC_Inventario : UserControl
    {
        private readonly InventarioRepository repositorio = new();
        private readonly TextBox txtBuscarInventario = new()
        {
            Name = "txtBuscarInventario", Width = 255, MaxLength = 3998,
            PlaceholderText = "Buscar por SKU, descripción o categoría"
        };
        private readonly ComboBox cmbCategoria = new()
        {
            Name = "cmbCategoria", Width = 189, DropDownStyle = ComboBoxStyle.DropDownList,
            AccessibleName = "Filtrar por categoría"
        };
        private readonly DataGridView dgvInventario = new()
        {
            Name = "dgvInventario", Dock = DockStyle.Fill, BackgroundColor = Color.White, ReadOnly = true,
            AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        public UC_Inventario()
        {
            InitializeComponent();
            ConstruirInterfazInventario();
            CargarInventario();
        }

        private void ConstruirInterfazInventario()
        {
            BackColor = Color.FromArgb(240, 243, 246);
            var vista = new TableLayoutPanel
            {
                ColumnCount = 1, RowCount = 3, Dock = DockStyle.Fill, Padding = new Padding(24, 18, 24, 20)
            };
            vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            vista.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            vista.Controls.Add(new Label
            {
                Text = "Control de inventario y refacciones",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 35, 45), AutoSize = true
            }, 0, 0);

            cmbCategoria.Items.Add("Todas las categorías");
            cmbCategoria.Items.AddRange(CategoriasRefaccion.Todas.Cast<object>().ToArray());
            cmbCategoria.SelectedIndex = 0;

            var filtros = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill };
            var nueva = CrearBoton("btnNuevaRefaccion", "+ NUEVA REFACCIÓN", Color.FromArgb(153, 65, 14));
            var pedir = CrearBoton("btnPedirRefaccion", "+ PEDIR REFACCIÓN", Color.FromArgb(34, 87, 148));
            filtros.Controls.AddRange([txtBuscarInventario, cmbCategoria, nueva, pedir]);
            vista.Controls.Add(filtros, 0, 1);

            DataGridViewHelper.Configurar(dgvInventario,
                ("Descripción de la Pieza", 155, 65f), ("Ubicación en Almacén", 125, 35f));
            vista.Controls.Add(dgvInventario, 0, 2);
            Controls.Add(vista);

            txtBuscarInventario.TextChanged += (_, _) => CargarInventario();
            cmbCategoria.SelectedIndexChanged += (_, _) => CargarInventario();
            nueva.Click += (_, _) => AbrirFicha();
            pedir.Click += (_, _) => PedirRefaccion();
            dgvInventario.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    EditarRefaccion(dgvInventario.Rows[e.RowIndex]);
                }
            };
            dgvInventario.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && dgvInventario.CurrentRow is DataGridViewRow fila)
                {
                    e.SuppressKeyPress = true;
                    EditarRefaccion(fila);
                }
            };
            dgvInventario.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewRow fila in dgvInventario.Rows)
                {
                    if (fila.DataBoundItem is DataRowView datos && datos["Stock Actual"] is 0)
                    {
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                        fila.DefaultCellStyle.ForeColor = Color.FromArgb(125, 29, 29);
                    }
                }
            };
            dgvInventario.CellFormatting += (_, e) =>
            {
                if (e.ColumnIndex >= 0 && dgvInventario.Columns[e.ColumnIndex].DataPropertyName == "Stock Actual"
                    && e.Value is 0)
                {
                    e.Value = "0 (Agotado)";
                    e.FormattingApplied = true;
                }
            };
        }

        private void CargarInventario(int? seleccionarId = null)
        {
            try
            {
                string? categoria = cmbCategoria.SelectedIndex > 0 ? cmbCategoria.SelectedItem as string : null;
                dgvInventario.DataSource = repositorio.Buscar(txtBuscarInventario.Text, categoria);
                if (seleccionarId is int id)
                {
                    foreach (DataGridViewRow fila in dgvInventario.Rows)
                    {
                        if (ObtenerId(fila) == id)
                        {
                            dgvInventario.CurrentCell = fila.Cells[0];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al cargar el inventario: " + ex.Message, "Error de conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AbrirFicha(RefaccionInventario? existente = null)
        {
            using var formulario = new FrmNuevaRefaccion(existente);
            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                CargarInventario(existente?.Id);
            }
        }

        private void EditarRefaccion(DataGridViewRow fila)
        {
            if (ObtenerId(fila) is not int id)
            {
                return;
            }

            try
            {
                if (repositorio.ObtenerPorId(id) is RefaccionInventario pieza)
                {
                    AbrirFicha(pieza);
                }
                else
                {
                    CargarInventario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al abrir la ficha: " + ex.Message, "Inventario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PedirRefaccion()
        {
            using var formulario = new FrmPedirRefaccion(ObtenerId(dgvInventario.CurrentRow));
            formulario.InventarioActualizado += (_, _) => CargarInventario(formulario.UltimaRefaccionRecibidaId);
            formulario.ShowDialog(this);
        }

        private static int? ObtenerId(DataGridViewRow? fila) =>
            fila?.DataBoundItem is DataRowView datos && datos["ID"] is int id ? id : null;

        private static Button CrearBoton(string nombre, string texto, Color fondo) => new()
        {
            Name = nombre, Text = texto, AutoSize = true, MinimumSize = new Size(174, 34),
            Padding = new Padding(7, 0, 7, 0), BackColor = fondo, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
    }
}
