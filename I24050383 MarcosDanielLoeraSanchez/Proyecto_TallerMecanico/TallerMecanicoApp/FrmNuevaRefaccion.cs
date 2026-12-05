using TallerMecanicoApp.Models;
using TallerMecanicoApp.Repositories;

namespace TallerMecanicoApp
{
    public partial class FrmNuevaRefaccion : Form
    {
        private readonly InventarioRepository repositorio = new();
        private readonly RefaccionInventario? existente;
        private readonly TextBox txtCodigo = new() { Name = "txtCodigo", MaxLength = 50 };
        private readonly TextBox txtNombre = new() { Name = "txtNombre", MaxLength = 160 };
        private readonly TextBox txtStock = new() { Name = "txtStock", Text = "0" };
        private readonly TextBox txtPrecioCompra = new();
        private readonly TextBox txtPrecioVenta = new();
        private readonly TextBox txtUbicacion = new() { MaxLength = 120 };
        private readonly ComboBox cmbCategoria = new()
        {
            Name = "cmbCategoria", DropDownStyle = ComboBoxStyle.DropDownList
        };

        public FrmNuevaRefaccion() : this(null)
        {
        }

        internal FrmNuevaRefaccion(RefaccionInventario? existente)
        {
            this.existente = existente;
            InitializeComponent();

            Text = existente is null ? "Registrar nueva refacción" : "Editar refacción";
            ClientSize = new Size(504, 382);
            MinimumSize = new Size(465, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(240, 243, 246);

            cmbCategoria.Items.AddRange(CategoriasRefaccion.Todas.Cast<object>().ToArray());
            cmbCategoria.SelectedItem = existente?.Categoria ?? CategoriasRefaccion.Predeterminada;
            if (existente is not null)
            {
                txtCodigo.Text = existente.Codigo;
                txtNombre.Text = existente.Nombre;
                txtStock.Text = existente.Stock.ToString();
                txtStock.ReadOnly = true;
                txtPrecioCompra.Text = existente.PrecioCompra.ToString("F2");
                txtPrecioVenta.Text = existente.PrecioVenta.ToString("F2");
                txtUbicacion.Text = existente.Ubicacion ?? "";
            }

            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            var campos = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 8, Padding = new Padding(18), Dock = DockStyle.Fill
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AgregarCampo(campos, 0, "Código SKU", txtCodigo);
            AgregarCampo(campos, 1, "Nombre o descripción", txtNombre);
            AgregarCampo(campos, 2, "Categoría", cmbCategoria);
            AgregarCampo(campos, 3, existente is null ? "Stock inicial" : "Stock actual", txtStock);
            AgregarCampo(campos, 4, "Precio de compra", txtPrecioCompra);
            AgregarCampo(campos, 5, "Precio de venta", txtPrecioVenta);
            AgregarCampo(campos, 6, "Ubicación", txtUbicacion);

            var guardar = new Button { Text = "Guardar refacción", AutoSize = true, Name = "btnGuardarRefaccion" };
            var cancelar = new Button { Text = "Cancelar", AutoSize = true, DialogResult = DialogResult.Cancel };
            guardar.Click += BtnGuardar_Click;
            var pie = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill };
            pie.Controls.AddRange([guardar, cancelar]);
            campos.Controls.Add(pie, 0, 7);
            campos.SetColumnSpan(pie, 2);
            AcceptButton = guardar;
            CancelButton = cancelar;
            Controls.Add(campos);
        }

        private static void AgregarCampo(TableLayoutPanel panel, int fila, string etiqueta, Control control)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            panel.Controls.Add(new Label { AutoSize = true, Text = etiqueta, Anchor = AnchorStyles.Left }, 0, fila);
            control.Dock = DockStyle.Top;
            control.AccessibleName = etiqueta;
            panel.Controls.Add(control, 1, fila);
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text)
                || cmbCategoria.SelectedItem is not string categoria)
            {
                MessageBox.Show(this, "Completa el código, el nombre y la categoría.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show(this, "El stock debe ser un número entero mayor o igual a cero.", "Stock no válido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecioCompra.Text.Trim(), out decimal compra) ||
                !decimal.TryParse(txtPrecioVenta.Text.Trim(), out decimal venta) ||
                !ComandosSql.EsImporteValido(compra) || !ComandosSql.EsImporteValido(venta))
            {
                MessageBox.Show(this, "Los precios deben ser no negativos y tener hasta diez enteros y dos decimales.",
                    "Precio no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (existente is null)
                {
                    repositorio.Registrar(txtCodigo.Text, txtNombre.Text, categoria, stock, compra, venta, txtUbicacion.Text);
                }
                else
                {
                    repositorio.ActualizarDatos(existente.Id, txtCodigo.Text, txtNombre.Text, categoria,
                        compra, venta, txtUbicacion.Text);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al guardar la refacción: " + ex.Message, "Inventario",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
