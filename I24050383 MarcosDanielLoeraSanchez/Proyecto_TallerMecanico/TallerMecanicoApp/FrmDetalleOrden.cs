using TallerMecanicoApp.Models;
using TallerMecanicoApp.Repositories;
using TallerMecanicoApp.Helpers;

namespace TallerMecanicoApp;

public sealed class FrmDetalleOrden : Form
{
    private readonly int ordenId;
    private readonly OrdenRepository ordenes = new();
    private readonly InventarioRepository inventario = new();
    private OrdenServicio? orden;

    private readonly Label lblOrden = new() { AutoSize = true, Text = "Cargando orden..." };
    private readonly Label lblVehiculo = new() { AutoSize = true };
    private readonly Label lblTotal = new() { AutoSize = true };
    private readonly TextBox txtFallaReportada = new() { Multiline = true, ReadOnly = true, Height = 48, Dock = DockStyle.Top };
    private readonly TextBox txtDiagnostico = new()
    {
        Multiline = true, MaxLength = 2000, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Enabled = false
    };

    private readonly DataGridView dgvFallas = CrearGrilla(("Componente", 145, 36f), ("Descripción", 190, 64f));
    private readonly DataGridView dgvManoObra = CrearGrilla(("Trabajo", 175, 65f), ("Falla", 130, 35f));
    private readonly DataGridView dgvRefacciones = CrearGrilla(("Refacción", 155, 58f), ("Falla", 130, 42f));
    private readonly DataGridView dgvMantenimientos = CrearGrilla(("Servicio", 170, 100f));
    private readonly ComboBox cmbSistema = CrearCombo(145);
    private readonly ComboBox cmbTipoFalla = CrearCombo(135);
    private readonly TextBox txtComponente = new() { MaxLength = 160, Width = 155 };
    private readonly TextBox txtDescripcionFalla = new() { MaxLength = 1000, Width = 180 };
    private readonly TextBox txtTrabajo = new() { MaxLength = 300, Width = 245 };
    private readonly NumericUpDown numCosto = CrearImporte();
    private readonly ComboBox cmbFallaManoObra = CrearCombo(215);
    private readonly ComboBox cmbRefaccion = CrearCombo(238);
    private readonly NumericUpDown numCantidad = new() { Minimum = 1, Maximum = int.MaxValue, Value = 1, Width = 75 };
    private readonly NumericUpDown numPrecio = CrearImporte();
    private readonly ComboBox cmbFallaRefaccion = CrearCombo(190);
    private readonly ComboBox cmbRegla = CrearCombo(325);
    private readonly NumericUpDown numKilometraje = new() { Maximum = int.MaxValue, Width = 125, ThousandsSeparator = true };

    private readonly Button btnGuardarDiagnostico = CrearBoton("Guardar diagnóstico");
    private readonly Button btnAgregarFalla = CrearBoton("Agregar falla");
    private readonly Button btnAgregarManoObra = CrearBoton("Agregar trabajo");
    private readonly Button btnAgregarRefaccion = CrearBoton("Consumir refacción");
    private readonly Button btnPedirRefaccion = CrearBoton("+ PEDIR REFACCIÓN");
    private readonly Button btnRegistrarServicio = CrearBoton("Registrar servicio");
    private readonly Button btnAvanzar = CrearBoton("Avanzar estado");

    public FrmDetalleOrden(int ordenId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ordenId);
        this.ordenId = ordenId;
        Text = $"Orden de servicio #{ordenId}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(890, 540);
        ConstruirInterfaz();

        Shown += (_, _) => CargarDetalle();
        FormClosing += (_, e) =>
        {
            e.Cancel = e.Cancel || (TieneDiagnosticoPendiente &&
                MessageBox.Show(this, "El diagnóstico tiene cambios sin guardar. ¿Cerrar la ventana?",
                    "Diagnóstico sin guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes);
        };

        btnGuardarDiagnostico.Click += (_, _) =>
            Guardar(() => ordenes.GuardarDiagnostico(ordenId, txtDiagnostico.Text), conservarDiagnostico: false);
        btnAgregarFalla.Click += (_, _) => AgregarFalla();
        btnAgregarManoObra.Click += (_, _) => AgregarManoObra();
        btnAgregarRefaccion.Click += (_, _) => AgregarRefaccion();
        btnPedirRefaccion.Click += (_, _) => PedirRefaccion((cmbRefaccion.SelectedItem as RefaccionInventario)?.Id, 1);
        btnRegistrarServicio.Click += (_, _) => RegistrarMantenimiento();
        btnAvanzar.Click += (_, _) => AvanzarEstado();
        cmbRefaccion.ValueMember = nameof(RefaccionInventario.Id);
        cmbRefaccion.SelectedIndexChanged += (_, _) =>
        {
            if (cmbRefaccion.SelectedItem is RefaccionInventario pieza)
            {
                numPrecio.Value = pieza.PrecioVenta;
            }
        };
    }

    public bool HayCambios { get; private set; }

    private bool TieneDiagnosticoPendiente =>
        orden is not null && orden.Estado != EstadoOrden.Entregado &&
        txtDiagnostico.Text.Trim() != (orden.DiagnosticoTecnico ?? "");

    private void ConstruirInterfaz()
    {
        var vista = new TableLayoutPanel { ColumnCount = 1, RowCount = 3, Dock = DockStyle.Fill, Padding = new Padding(12) };
        vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        vista.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        vista.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var encabezado = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        encabezado.Controls.AddRange([lblOrden, lblVehiculo, lblTotal]);
        vista.Controls.Add(encabezado, 0, 0);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(CrearPaginaDiagnostico());
        tabs.TabPages.Add(CrearPagina("Fallas confirmadas", dgvFallas, CrearEditor(btnAgregarFalla,
            ("Sistema", cmbSistema), ("Tipo de falla", cmbTipoFalla), ("Componente", txtComponente),
            ("Descripción opcional", txtDescripcionFalla))));
        tabs.TabPages.Add(CrearPagina("Mano de obra", dgvManoObra, CrearEditor(btnAgregarManoObra,
            ("Trabajo realizado", txtTrabajo), ("Costo", numCosto), ("Falla vinculada", cmbFallaManoObra))));
        var editorRefacciones = CrearEditor(btnAgregarRefaccion,
            ("Refacción en almacén", cmbRefaccion), ("Cantidad", numCantidad), ("Precio unitario", numPrecio),
            ("Falla vinculada", cmbFallaRefaccion));
        btnPedirRefaccion.Margin = btnAgregarRefaccion.Margin;
        editorRefacciones.Controls.Add(btnPedirRefaccion);
        tabs.TabPages.Add(CrearPagina("Refacciones", dgvRefacciones, editorRefacciones));
        tabs.TabPages.Add(CrearPagina("Mantenimiento", dgvMantenimientos, CrearEditor(btnRegistrarServicio,
            ("Regla aplicable", cmbRegla), ("Kilometraje", numKilometraje))));
        vista.Controls.Add(tabs, 0, 1);

        var pie = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false
        };
        var cerrar = new Button { Text = "Cerrar ventana", AutoSize = true };
        cerrar.Click += (_, _) => Close();
        var actualizar = new Button { Text = "Actualizar", AutoSize = true };
        actualizar.Click += (_, _) => CargarDetalle();
        pie.Controls.AddRange([cerrar, btnAvanzar, actualizar]);
        vista.Controls.Add(pie, 0, 2);

        Controls.Add(vista);
    }

    private TabPage CrearPaginaDiagnostico()
    {
        var pagina = new TabPage("Diagnóstico");
        var panel = new TableLayoutPanel
        {
            ColumnCount = 1, RowCount = 5, Dock = DockStyle.Fill, Padding = new Padding(8)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(new Label { Text = "Falla reportada", AutoSize = true }, 0, 0);
        panel.Controls.Add(txtFallaReportada, 0, 1);
        panel.Controls.Add(new Label { Text = "Diagnóstico técnico", AutoSize = true }, 0, 2);
        panel.Controls.Add(txtDiagnostico, 0, 3);
        panel.Controls.Add(btnGuardarDiagnostico, 0, 4);
        pagina.Controls.Add(panel);
        return pagina;
    }

    private static TabPage CrearPagina(string titulo, DataGridView grilla, Control editor)
    {
        var pagina = new TabPage(titulo);
        var panel = new TableLayoutPanel
        {
            ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill, Padding = new Padding(8)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(grilla, 0, 0);
        panel.Controls.Add(editor, 0, 1);
        pagina.Controls.Add(panel);
        return pagina;
    }

    private static FlowLayoutPanel CrearEditor(Button boton, params (string Etiqueta, Control Control)[] campos)
    {
        var editor = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill };
        foreach (var (etiqueta, control) in campos)
        {
            control.AccessibleName = etiqueta;
            var campo = new FlowLayoutPanel
            {
                AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            campo.Controls.Add(new Label { Text = etiqueta, AutoSize = true });
            campo.Controls.Add(control);
            editor.Controls.Add(campo);
        }

        boton.Margin = new Padding(6, 21, 0, 0);
        editor.Controls.Add(boton);
        return editor;
    }

    private void CargarDetalle(bool conservarDiagnostico = true)
    {
        string? borrador = conservarDiagnostico && TieneDiagnosticoPendiente ? txtDiagnostico.Text : null;
        DeshabilitarEdicion();
        try
        {
            DetalleOrden detalle = ordenes.ObtenerDetalle(ordenId);
            orden = detalle.Orden;

            lblOrden.Text = $"Orden #{ordenId}   |   {orden.Estado.AValorSql()}" +
                (orden.FechaEntrega is DateTime entrega ? $"   |   Entregada el {entrega:g}" : "");
            lblVehiculo.Text = $"{detalle.Vehiculo}   |   {detalle.Cliente}   |   Entrada: {orden.FechaEntrada:g}   |   {orden.KilometrajeEntrada:N0} km";
            lblTotal.Text = $"Total de la orden: {orden.CalcularTotal():N2}";
            txtFallaReportada.Text = orden.FallaReportada;
            txtDiagnostico.Text = orden.Estado == EstadoOrden.Entregado
                ? orden.DiagnosticoTecnico ?? ""
                : borrador ?? orden.DiagnosticoTecnico ?? "";

            CargarGrillas(detalle);
            if (orden.Estado == EstadoOrden.Entregado)
            {
                btnAvanzar.Text = "Orden de solo lectura";
                return;
            }

            CargarOpciones(orden);
            HabilitarEdicion(orden);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "No se pudo cargar el detalle: " + ex.Message, "Orden de servicio",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarGrillas(DetalleOrden detalle)
    {
        var fallasPorId = detalle.Orden.Fallas.ToDictionary(falla => falla.OrdenFallaId);
        string NombreFalla(int? id) => id is int fallaId ? fallasPorId[fallaId].Componente : "General";

        dgvFallas.DataSource = detalle.Orden.Fallas.Select(falla =>
            new { falla.Sistema, Tipo = falla.TipoFalla, falla.Componente, Descripción = falla.Descripcion }).ToList();
        dgvManoObra.DataSource = detalle.Orden.ManoObra.Select(linea =>
            new { Trabajo = linea.Descripcion, linea.Costo, Falla = NombreFalla(linea.OrdenFallaId) }).ToList();
        dgvRefacciones.DataSource = detalle.Orden.Refacciones.Select(linea =>
            new { Refacción = detalle.NombresRefacciones[linea.RefaccionId], linea.Cantidad,
                Precio = linea.PrecioUnitario, linea.Subtotal, Falla = NombreFalla(linea.OrdenFallaId) }).ToList();
        dgvMantenimientos.DataSource = detalle.Mantenimientos.Select(servicio =>
            new { servicio.Servicio, Fecha = servicio.FechaServicio, Kilometraje = servicio.Kilometraje }).ToList();
    }

    private void CargarOpciones(OrdenServicio datos)
    {
        CatalogosOrden catalogos = ordenes.ObtenerCatalogos(ordenId);
        Vincular(cmbSistema, catalogos.Sistemas, nameof(OpcionCatalogo.Nombre));
        Vincular(cmbTipoFalla, catalogos.Tipos, nameof(OpcionCatalogo.Nombre));
        Vincular(cmbRegla, catalogos.Reglas, nameof(OpcionCatalogo.Nombre));

        var opcionesFalla = datos.Fallas
            .Select(falla => new FallaOpcional(falla.OrdenFallaId, $"{falla.Componente} · {falla.TipoFalla}")).ToList();
        opcionesFalla.Insert(0, new FallaOpcional(null, "General, sin falla vinculada"));
        Vincular(cmbFallaManoObra, opcionesFalla, nameof(FallaOpcional.Etiqueta));
        Vincular(cmbFallaRefaccion, opcionesFalla.ToList(), nameof(FallaOpcional.Etiqueta));

        Vincular(cmbRefaccion, inventario.ObtenerCatalogo(), nameof(RefaccionInventario.Etiqueta));
        numKilometraje.Minimum = datos.KilometrajeEntrada;
    }

    private void DeshabilitarEdicion()
    {
        foreach (var control in ControlesEditables())
        {
            control.Enabled = false;
        }
    }

    private void HabilitarEdicion(OrdenServicio datos)
    {
        foreach (var control in ControlesEditables())
        {
            control.Enabled = true;
        }

        btnAgregarFalla.Enabled = cmbSistema.Items.Count > 0 && cmbTipoFalla.Items.Count > 0;
        btnAgregarRefaccion.Enabled = cmbRefaccion.Items.Count > 0;
        btnRegistrarServicio.Enabled = cmbRegla.Items.Count > 0;
        if (datos.SiguienteEstado is EstadoOrden siguiente)
        {
            btnAvanzar.Text = siguiente == EstadoOrden.Entregado ? "Entregar orden" : $"Pasar a {siguiente.AValorSql()}";
        }
    }

    private Control[] ControlesEditables() =>
    [
        txtDiagnostico, btnGuardarDiagnostico, cmbSistema, cmbTipoFalla, txtComponente, txtDescripcionFalla,
        btnAgregarFalla, txtTrabajo, numCosto, cmbFallaManoObra, btnAgregarManoObra, cmbRefaccion, numCantidad,
        numPrecio, cmbFallaRefaccion, btnAgregarRefaccion, btnPedirRefaccion,
        cmbRegla, numKilometraje, btnRegistrarServicio, btnAvanzar
    ];

    private bool Guardar(Action accion, bool conservarDiagnostico = true, Action? alFaltarStock = null)
    {
        if (orden is null || orden.Estado == EstadoOrden.Entregado)
        {
            return false;
        }

        try
        {
            accion();
            HayCambios = true;
            CargarDetalle(conservarDiagnostico);
            return true;
        }
        catch (StockInsuficienteException) when (alFaltarStock is not null)
        {
            alFaltarStock();
            return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "No se guardó el cambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            CargarDetalle();
            return false;
        }
    }

    private void AgregarFalla()
    {
        if (cmbSistema.SelectedItem is OpcionCatalogo sistema && cmbTipoFalla.SelectedItem is OpcionCatalogo tipo &&
            Guardar(() => ordenes.AgregarFalla(ordenId, sistema.Id, tipo.Id, txtComponente.Text, txtDescripcionFalla.Text)))
        {
            txtComponente.Clear();
            txtDescripcionFalla.Clear();
        }
    }

    private void AgregarManoObra()
    {
        if (Guardar(() => ordenes.AgregarManoObra(ordenId, new LineaManoObra(txtTrabajo.Text, numCosto.Value,
            (cmbFallaManoObra.SelectedItem as FallaOpcional)?.Id))))
        {
            txtTrabajo.Clear();
            numCosto.Value = 0;
        }
    }

    private void AgregarRefaccion()
    {
        if (cmbRefaccion.SelectedItem is not RefaccionInventario refaccion)
        {
            return;
        }

        int cantidad = (int)numCantidad.Value;
        if (cantidad > refaccion.Stock)
        {
            PedirRefaccion(refaccion.Id, cantidad - refaccion.Stock);
            return;
        }

        // La transacción vuelve a comprobar las existencias actuales en la base de datos.
        if (Guardar(() => ordenes.AgregarRefaccion(ordenId, new LineaRefaccion(refaccion.Id, cantidad,
            numPrecio.Value, (cmbFallaRefaccion.SelectedItem as FallaOpcional)?.Id)),
            alFaltarStock: () => PedirRefaccion(refaccion.Id, cantidad)))
        {
            numCantidad.Value = 1;
        }
    }

    private void PedirRefaccion(int? refaccionId, int cantidad)
    {
        if (orden is null || orden.Estado == EstadoOrden.Entregado)
        {
            return;
        }

        using var formulario = new FrmPedirRefaccion(refaccionId, cantidad, ordenId);
        formulario.InventarioActualizado += (_, _) =>
        {
            CargarDetalle();
            if (formulario.UltimaRefaccionRecibidaId is int recibida)
            {
                cmbRefaccion.SelectedValue = recibida;
            }
        };
        formulario.ShowDialog(this);
    }

    private void RegistrarMantenimiento()
    {
        if (cmbRegla.SelectedItem is OpcionCatalogo regla)
        {
            Guardar(() => ordenes.RegistrarMantenimiento(ordenId, regla.Id, (int)numKilometraje.Value));
        }
    }

    private void AvanzarEstado()
    {
        if (orden?.SiguienteEstado is not EstadoOrden siguiente)
        {
            return;
        }

        if (TieneDiagnosticoPendiente)
        {
            MessageBox.Show(this, "Guarda el diagnóstico antes de cambiar el estado.", "Diagnóstico sin guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (siguiente == EstadoOrden.Entregado &&
            MessageBox.Show(this, "¿Confirmas la entrega? La orden quedará disponible solo para consulta.",
                "Entregar orden", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        Guardar(() => ordenes.CambiarEstado(ordenId, siguiente));
    }

    private static void Vincular<T>(ComboBox combo, List<T> items, string propiedad)
    {
        combo.DisplayMember = propiedad;
        combo.DataSource = items;
    }

    private static ComboBox CrearCombo(int ancho) => new() { Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList };

    private static NumericUpDown CrearImporte() => new()
    {
        Minimum = 0, Maximum = ComandosSql.ImporteMaximo, DecimalPlaces = 2, ThousandsSeparator = true, Width = 110
    };

    private static Button CrearBoton(string texto) => new() { Text = texto, AutoSize = true, Enabled = false };

    private static DataGridView CrearGrilla(params (string Campo, int AnchoMinimo, float Peso)[] flexibles)
    {
        var grilla = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = SystemColors.Window
        };
        DataGridViewHelper.Configurar(grilla, flexibles);
        return grilla;
    }

    private sealed record FallaOpcional(int? Id, string Etiqueta);
}
