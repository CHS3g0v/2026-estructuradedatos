using TallerMecanicoApp.Helpers;
using TallerMecanicoApp.Models;
using TallerMecanicoApp.Repositories;
using TallerMecanicoApp.Services;

namespace TallerMecanicoApp;

internal sealed class FrmPedirRefaccion : Form
{
    private static readonly string[] Proveedores = ["AutoZone Mayoreo", "Refaccionaria del Norte", "Agencia OEM"];
    private readonly InventarioRepository inventario = new();
    private readonly ColaPedidosRefacciones cola = ColaPedidosRefacciones.Compartida;
    private readonly int? ordenId;
    private readonly int? seleccionInicial;
    private bool cargando;

    private readonly CheckBox chkNueva = new() { Text = "Capturar pieza nueva", AutoSize = true, Name = "chkNueva" };
    private readonly ComboBox cmbPieza = CrearCombo("cmbPieza", 328);
    private readonly TextBox txtCodigo = new() { Name = "txtCodigo", Width = 130, MaxLength = 50 };
    private readonly TextBox txtNombre = new() { Name = "txtNombre", Width = 220, MaxLength = 160 };
    private readonly TextBox txtMarca = new() { Name = "txtMarca", Width = 139, MaxLength = 80 };
    private readonly ComboBox cmbCategoria = CrearCombo("cmbCategoria", 195);
    private readonly ComboBox cmbProveedor = CrearCombo("cmbProveedor", 192);
    private readonly NumericUpDown numCantidad = new()
    {
        Name = "numCantidad", Minimum = 1, Maximum = int.MaxValue, Value = 1, Width = 100
    };
    private readonly NumericUpDown numPrecio = new()
    {
        Name = "numPrecio", Minimum = 0, Maximum = ComandosSql.ImporteMaximo, DecimalPlaces = 2,
        ThousandsSeparator = true, Width = 115
    };

    private readonly Button btnEncolar = new() { Text = "Agregar a la cola", Name = "btnEncolar", AutoSize = true };
    private readonly Button btnRecibir = new()
    {
        Text = "Simular Recepción de Pedido", Name = "btnRecibir", AutoSize = true
    };
    private readonly Label lblEstado = new() { Name = "lblEstado", AutoSize = true };
    private readonly DataGridView dgvPendientes = new()
    {
        Name = "dgvPendientes", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White
    };

    public FrmPedirRefaccion(int? refaccionId = null, int cantidad = 1, int? ordenId = null)
    {
        seleccionInicial = refaccionId;
        this.ordenId = ordenId;
        Text = ordenId is int id ? $"Simular pedido de refacciones · Orden #{id}" : "Simular pedido de refacciones";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(980, 610);
        MinimumSize = new Size(865, 550);
        numCantidad.Value = Math.Max(1, cantidad);

        cmbProveedor.Items.AddRange(Proveedores);
        cmbProveedor.SelectedIndex = 0;
        cmbPieza.DisplayMember = nameof(RefaccionInventario.Etiqueta);
        cmbPieza.ValueMember = nameof(RefaccionInventario.Id);
        cmbPieza.DropDownWidth = 510;
        DataGridViewHelper.Configurar(dgvPendientes, ("Refacción", 160, 58f), ("Proveedor", 135, 42f));
        ConstruirInterfaz();

        chkNueva.CheckedChanged += (_, _) => CambiarModo();
        cmbPieza.SelectedIndexChanged += (_, _) =>
        {
            if (!cargando && !chkNueva.Checked)
            {
                MostrarDatosExistentes();
            }
        };
        btnEncolar.Click += (_, _) => Encolar();
        btnRecibir.Click += (_, _) => RecibirSiguiente();
        Shown += (_, _) =>
        {
            try
            {
                CargarCatalogo(seleccionInicial);
                CambiarModo();
            }
            catch (Exception ex)
            {
                chkNueva.Checked = true;
                lblEstado.Text = "No se pudo cargar el catálogo: " + ex.Message;
            }

            CargarCola();
        };
    }

    public event EventHandler? InventarioActualizado;

    public int? UltimaRefaccionRecibidaId { get; private set; }

    private void ConstruirInterfaz()
    {
        var vista = new TableLayoutPanel
        {
            ColumnCount = 1, RowCount = 7, Dock = DockStyle.Fill, Padding = new Padding(14)
        };
        for (int fila = 0; fila < 4; fila++)
        {
            vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        vista.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        vista.Controls.Add(new Label
        {
            Text = "Pedidos pendientes durante esta sesión",
            AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold)
        }, 0, 0);

        var selector = CrearFila();
        selector.Controls.AddRange([Campo("Pieza del catálogo", cmbPieza), chkNueva]);
        chkNueva.Margin = new Padding(8, 22, 3, 3);
        vista.Controls.Add(selector, 0, 1);

        var datos = CrearFila();
        datos.Controls.AddRange([Campo("Código SKU", txtCodigo), Campo("Nombre o descripción", txtNombre),
            Campo("Marca (pieza nueva)", txtMarca), Campo("Categoría", cmbCategoria)]);
        vista.Controls.Add(datos, 0, 2);

        var solicitud = CrearFila();
        solicitud.Controls.AddRange([Campo("Proveedor simulado", cmbProveedor), Campo("Cantidad", numCantidad),
            Campo("Precio unitario estimado", numPrecio), btnEncolar]);
        btnEncolar.Margin = new Padding(8, 22, 3, 3);
        vista.Controls.Add(solicitud, 0, 3);
        vista.Controls.Add(dgvPendientes, 0, 4);

        var acciones = CrearFila();
        var cerrar = new Button { Text = "Cerrar", AutoSize = true };
        cerrar.Click += (_, _) => Close();
        acciones.Controls.AddRange([btnRecibir, cerrar]);
        vista.Controls.Add(acciones, 0, 5);
        vista.Controls.Add(lblEstado, 0, 6);
        Controls.Add(vista);
    }

    private void CargarCatalogo(int? seleccionada)
    {
        cargando = true;
        try
        {
            cmbPieza.DataSource = inventario.ObtenerCatalogo();
            cmbPieza.SelectedIndex = -1;
            if (seleccionada is int id)
            {
                cmbPieza.SelectedValue = id;
            }

            chkNueva.Checked = cmbPieza.SelectedItem is null;
        }
        finally
        {
            cargando = false;
        }
    }

    private void CambiarModo()
    {
        cmbPieza.Enabled = !chkNueva.Checked;
        txtCodigo.ReadOnly = txtNombre.ReadOnly = txtMarca.ReadOnly = !chkNueva.Checked;
        cmbCategoria.Enabled = chkNueva.Checked;
        if (cargando)
        {
            return;
        }

        if (chkNueva.Checked)
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtMarca.Clear();
            numPrecio.Value = 0;
            CargarCategorias();
            btnEncolar.Enabled = true;
        }
        else
        {
            if (cmbPieza.SelectedIndex < 0 && cmbPieza.Items.Count > 0)
            {
                cmbPieza.SelectedIndex = 0;
            }

            MostrarDatosExistentes();
        }
    }

    private void MostrarDatosExistentes()
    {
        var pieza = cmbPieza.SelectedItem as RefaccionInventario;
        txtCodigo.Text = pieza?.Codigo ?? "";
        txtNombre.Text = pieza?.Nombre ?? "";
        txtMarca.Clear();
        numPrecio.Value = pieza?.PrecioCompra ?? 0;
        CargarCategorias(pieza?.Categoria);
        btnEncolar.Enabled = pieza is not null;
    }

    private void CargarCategorias(string? categoria = null)
    {
        cmbCategoria.Items.Clear();
        cmbCategoria.Items.AddRange(CategoriasRefaccion.Todas.Cast<object>().ToArray());
        if (categoria is not null && !cmbCategoria.Items.Contains(categoria))
        {
            cmbCategoria.Items.Add(categoria);
        }

        cmbCategoria.SelectedItem = categoria ?? CategoriasRefaccion.Predeterminada;
    }

    private void Encolar()
    {
        var pieza = chkNueva.Checked ? null : cmbPieza.SelectedItem as RefaccionInventario;
        if (!chkNueva.Checked && pieza is null)
        {
            return;
        }

        if (cmbCategoria.SelectedItem is not string categoria || cmbProveedor.SelectedItem is not string proveedor)
        {
            lblEstado.Text = "Selecciona categoría y proveedor.";
            return;
        }

        try
        {
            var pedido = cola.Encolar(pieza?.Id, txtCodigo.Text, txtNombre.Text,
                chkNueva.Checked ? txtMarca.Text : null, categoria, numPrecio.Value, (int)numCantidad.Value,
                proveedor, ordenId);
            CargarCola();
            lblEstado.Text = $"Pedido #{pedido.Folio} en cola: {pedido.Cantidad:N0} unidades de {pedido.Codigo}.";
        }
        catch (Exception ex)
        {
            lblEstado.Text = "No se pudo agregar el pedido: " + ex.Message;
        }
    }

    private void RecibirSiguiente()
    {
        RecepcionPedido? recepcion;
        try
        {
            recepcion = cola.RecibirSiguiente();
        }
        catch (Exception ex)
        {
            lblEstado.Text = "La recepción no se guardó. El pedido sigue en cola. " + ex.Message;
            return;
        }

        if (recepcion is null)
        {
            return;
        }

        UltimaRefaccionRecibidaId = recepcion.RefaccionId;
        CargarCola();
        InventarioActualizado?.Invoke(this, EventArgs.Empty);
        lblEstado.Text = $"Pedido #{recepcion.Pedido.Folio} recibido. Se sumaron {recepcion.Pedido.Cantidad:N0} unidades de {recepcion.Pedido.Codigo}.";
        try
        {
            CargarCatalogo(recepcion.RefaccionId);
            CambiarModo();
        }
        catch (Exception ex)
        {
            lblEstado.Text += " No se pudo recargar el catálogo: " + ex.Message;
        }
    }

    private void CargarCola()
    {
        var pendientes = cola.ObtenerPendientes();
        dgvPendientes.DataSource = pendientes.Select(pedido => new
        {
            pedido.Folio, SKU = pedido.Codigo, Refacción = pedido.DescripcionInventario,
            Categoría = pedido.Categoria, pedido.Cantidad, pedido.Proveedor,
            PrecioEstimado = pedido.PrecioEstimado, Orden = pedido.OrdenId
        }).ToList();
        if (dgvPendientes.Columns["PrecioEstimado"] is DataGridViewColumn precio)
        {
            precio.HeaderText = "Precio estimado";
            precio.DefaultCellStyle.Format = "C2";
        }

        btnRecibir.Enabled = pendientes.Count > 0;
    }

    private static FlowLayoutPanel CrearFila() => new()
    {
        AutoSize = true, Dock = DockStyle.Fill, WrapContents = true
    };

    private static FlowLayoutPanel Campo(string etiqueta, Control control)
    {
        control.AccessibleName = etiqueta;
        var campo = new FlowLayoutPanel
        {
            AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        campo.Controls.Add(new Label { AutoSize = true, Text = etiqueta });
        campo.Controls.Add(control);
        return campo;
    }

    private static ComboBox CrearCombo(string nombre, int ancho) => new()
    {
        Name = nombre, Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList
    };
}
