using System.ComponentModel;
using TallerMecanicoApp.Repositories;
using TallerMecanicoApp.Services;
using TallerMecanicoApp.Services.Analisis;
using TallerMecanicoApp.Helpers;

namespace TallerMecanicoApp
{
    public partial class UC_Reportes : UserControl
    {
        private static readonly Color Fondo = Color.FromArgb(240, 243, 246);
        private static readonly Color Texto = Color.FromArgb(30, 35, 45);
        private static readonly Color Azul = Color.FromArgb(38, 92, 160);

        private readonly DateTimePicker fechaDesde = CrearFecha("fechaDesde", DateTime.Today.AddDays(-29));
        private readonly DateTimePicker fechaHasta = CrearFecha("fechaHasta", DateTime.Today);
        private readonly Button btnOrigen = CrearBoton("btnOrigen", "Usar datos de prueba");
        private readonly Button btnActualizar = CrearBoton("btnActualizar", "Actualizar");
        private readonly Button btnExportar = CrearBoton("btnExportar", "Exportar Reporte (.TXT)");
        private readonly Button btnSiguiente = CrearBoton("btnSiguiente", "Abrir siguiente orden");
        private readonly Label lblTotal = CrearCifra("lblTotal");
        private readonly Label lblPromedio = CrearCifra("lblPromedio");
        private readonly Label lblCola = CrearCifra("lblCola");
        private readonly Label lblEstado = new() { Name = "lblEstado", AutoSize = true, ForeColor = Texto };

        private readonly DataGridView dgvRanking = CrearTabla("dgvRanking",
            ("Sistema", "Sistema", null), ("TipoFalla", "Tipo de falla", null),
            ("Incidencias", "Incidencias", "N0"), ("CostoTotal", "Costo atribuido", "C2"));

        private readonly DataGridView dgvAlertas = CrearTabla("dgvAlertas",
            ("Placa", "Placa", null), ("Servicio", "Servicio preventivo", null),
            ("Estado", "Estado", null), ("Actual", "Actual (km)", "N0"),
            ("Objetivo", "Objetivo (km)", "N0"), ("Restantes", "Restan (km)", "N0"),
            ("Base", "Base del cálculo", null));

        private readonly DataGridView dgvCola = CrearTabla("dgvCola",
            ("Posicion", "Turno", "N0"), ("OrdenId", "Orden", null), ("Placa", "Placa", null),
            ("FechaEntrada", "Recepción", "g"), ("Kilometraje", "Kilometraje", "N0"),
            ("FallaReportada", "Falla reportada", null));

        private ReporteAnalitico? reporte;
        private bool usarDatosMock;
        private bool cargando;
        private string NombreOrigen => usarDatosMock ? "Datos de prueba" : "SQL Server";

        public UC_Reportes()
        {
            InitializeComponent();
            DataGridViewHelper.Configurar(dgvRanking, ("TipoFalla", 160, 100f));
            DataGridViewHelper.Configurar(dgvAlertas, ("Servicio", 175, 100f));
            DataGridViewHelper.Configurar(dgvCola, ("FallaReportada", 175, 100f));
            ConstruirInterfaz();
            btnExportar.Enabled = false;
            btnSiguiente.Enabled = false;

            Load += async (_, _) =>
            {
                if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                {
                    await ActualizarReporteAsync();
                }
            };
            btnActualizar.Click += async (_, _) => await ActualizarReporteAsync();
            btnOrigen.Click += async (_, _) =>
            {
                usarDatosMock = !usarDatosMock;
                btnOrigen.Text = usarDatosMock ? "Usar SQL Server" : "Usar datos de prueba";
                await ActualizarReporteAsync();
            };
            btnExportar.Click += (_, _) => Exportar();
            btnSiguiente.Click += async (_, _) => await AbrirSiguienteAsync();
            fechaDesde.ValueChanged += (_, _) => InvalidarReporte("Pulsa Actualizar para aplicar el periodo.");
            fechaHasta.ValueChanged += (_, _) => InvalidarReporte("Pulsa Actualizar para aplicar el periodo.");
        }

        private void ConstruirInterfaz()
        {
            BackColor = Fondo;
            var estructura = new TableLayoutPanel
            {
                ColumnCount = 1, RowCount = 5, Dock = DockStyle.Fill, Padding = new Padding(16)
            };
            estructura.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            estructura.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            estructura.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            estructura.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            estructura.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var titulo = new Label
            {
                Text = "Reportes del taller",
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Texto,
                Margin = new Padding(3, 0, 3, 8)
            };
            estructura.Controls.Add(titulo, 0, 0);

            var opciones = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
            opciones.Controls.AddRange([
                CrearCampoFecha("Entregadas desde", fechaDesde), CrearCampoFecha("Entregadas hasta", fechaHasta),
                btnActualizar, btnOrigen, btnExportar
            ]);
            foreach (Button boton in new[] { btnActualizar, btnOrigen, btnExportar })
            {
                boton.Margin = new Padding(5, 20, 4, 3);
            }

            estructura.Controls.Add(opciones, 0, 1);
            var metricas = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, AutoSize = true, Dock = DockStyle.Fill };
            for (int i = 0; i < 3; i++)
            {
                metricas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            }

            metricas.Controls.Add(CrearTarjeta("Total facturado", lblTotal), 0, 0);
            metricas.Controls.Add(CrearTarjeta("Promedio por orden", lblPromedio), 1, 0);
            metricas.Controls.Add(CrearTarjeta("Órdenes en cola", lblCola), 2, 0);
            estructura.Controls.Add(metricas, 0, 2);

            var tablas = new TabControl { Dock = DockStyle.Fill };
            tablas.TabPages.Add(CrearPagina("Ranking de fallas", dgvRanking));
            tablas.TabPages.Add(CrearPagina("Alertas preventivas actuales", dgvAlertas));
            tablas.TabPages.Add(CrearPagina("Cola actual de atención", dgvCola, btnSiguiente));
            estructura.Controls.Add(tablas, 0, 3);
            estructura.Controls.Add(lblEstado, 0, 4);
            Controls.Add(estructura);
        }

        private async Task ActualizarReporteAsync()
        {
            if (cargando || IsDisposed)
            {
                return;
            }

            DateOnly desde = DateOnly.FromDateTime(fechaDesde.Value);
            DateOnly hasta = DateOnly.FromDateTime(fechaHasta.Value);
            if (desde > hasta)
            {
                InvalidarReporte("La fecha inicial no puede ser posterior a la final.");
                return;
            }

            cargando = true;
            InvalidarReporte($"Cargando reporte de {NombreOrigen}...");
            CambiarControlesDeCarga(false);
            bool esPrueba = usarDatosMock;

            try
            {
                ReporteAnalitico calculado = await Task.Run(() =>
                    ServicioReportes.Generar(CargarDatos(esPrueba), desde, hasta));
                if (!IsDisposed && !Disposing)
                {
                    reporte = calculado;
                    Mostrar(calculado);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    InvalidarReporte("No se pudo cargar el reporte: " + ex.Message);
                }
            }
            finally
            {
                cargando = false;
                if (!IsDisposed && !Disposing)
                {
                    CambiarControlesDeCarga(true);
                }
            }
        }

        private static DatosReporte CargarDatos(bool esPrueba)
        {
            if (!esPrueba)
            {
                return new ReportesRepository().Cargar();
            }

            var mock = new DatosMockService();
            return new DatosReporte(mock.ObtenerOrdenes(), mock.ObtenerVehiculos(),
                mock.ObtenerServiciosRealizados(), mock.ObtenerReglasMantenimiento());
        }

        private void Mostrar(ReporteAnalitico resultado)
        {
            lblTotal.Text = resultado.TotalFacturado.ToString("C2");
            lblPromedio.Text = resultado.PromedioPorOrden?.ToString("C2") ?? "Sin entregas";
            lblCola.Text = resultado.Cola.Count.ToString("N0");
            lblEstado.Text = $"{NombreOrigen} · {resultado.OrdenesEntregadas:N0} órdenes entregadas en el periodo";

            dgvRanking.DataSource = resultado.Ranking.ToList();
            dgvAlertas.DataSource = resultado.Alertas.Select(alerta => new
            {
                alerta.Placa,
                Servicio = alerta.Regla.ServicioSugerido,
                alerta.Estado,
                Actual = alerta.KilometrajeActual,
                Objetivo = alerta.KilometrajeObjetivo,
                Restantes = alerta.KilometrosRestantes,
                Base = alerta.TieneHistorial ? "Último servicio" : "Desde 0 (sin historial)"
            }).ToList();
            dgvCola.DataSource = resultado.Cola.ToList();
            btnExportar.Enabled = true;
            btnSiguiente.Enabled = !usarDatosMock && resultado.Cola.Count > 0;
        }

        private void InvalidarReporte(string mensaje)
        {
            reporte = null;
            lblEstado.Text = mensaje;
            lblTotal.Text = lblPromedio.Text = lblCola.Text = "—";
            dgvRanking.DataSource = dgvAlertas.DataSource = dgvCola.DataSource = null;
            btnExportar.Enabled = btnSiguiente.Enabled = false;
        }

        private void CambiarControlesDeCarga(bool habilitar)
        {
            fechaDesde.Enabled = fechaHasta.Enabled = btnOrigen.Enabled = btnActualizar.Enabled = habilitar;
        }

        private async Task AbrirSiguienteAsync()
        {
            if (usarDatosMock || reporte is null || reporte.Cola.Count == 0)
            {
                return;
            }

            using var detalle = new FrmDetalleOrden(reporte.Cola[0].OrdenId);
            detalle.ShowDialog(this);
            await ActualizarReporteAsync();
        }

        private void Exportar()
        {
            if (reporte is null)
            {
                return;
            }

            using var dialogo = new SaveFileDialog
            {
                Title = "Exportar reporte del taller",
                Filter = "Archivo de texto (*.txt)|*.txt",
                DefaultExt = "txt",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = $"AutoFix_Reporte_{reporte.Desde:yyyyMMdd}_{reporte.Hasta:yyyyMMdd}.txt"
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                GuardarReporteActual(dialogo.FileName);
                lblEstado.Text = $"Reporte guardado: {Path.GetFileName(dialogo.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo guardar el reporte: " + ex.Message, "Exportar reporte",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void GuardarReporteActual(string ruta)
        {
            if (reporte is null)
            {
                throw new InvalidOperationException("Actualiza el reporte antes de exportarlo.");
            }

            ExportadorReporte.Guardar(ruta, reporte, NombreOrigen);
        }

        private static FlowLayoutPanel CrearCampoFecha(string titulo, DateTimePicker fecha)
        {
            fecha.AccessibleName = titulo;
            var campo = new FlowLayoutPanel
            {
                AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            campo.Controls.Add(new Label { Text = titulo, AutoSize = true, ForeColor = Texto });
            campo.Controls.Add(fecha);
            return campo;
        }

        private static Control CrearTarjeta(string titulo, Label cifra)
        {
            var tarjeta = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                BackColor = Color.White, Padding = new Padding(10, 7, 10, 7),
                Margin = new Padding(3, 8, 7, 8), AutoSize = true
            };
            tarjeta.Controls.Add(new Label { Text = titulo, AutoSize = true, ForeColor = Texto });
            tarjeta.Controls.Add(cifra);
            return tarjeta;
        }

        private static TabPage CrearPagina(string titulo, DataGridView tabla, Button? accion = null)
        {
            var pagina = new TabPage(titulo) { Padding = new Padding(6), BackColor = Color.White };
            if (accion is null)
            {
                pagina.Controls.Add(tabla);
                return pagina;
            }

            var contenido = new TableLayoutPanel { ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contenido.Controls.Add(accion, 0, 0);
            contenido.Controls.Add(tabla, 0, 1);
            pagina.Controls.Add(contenido);
            return pagina;
        }

        private static DataGridView CrearTabla(string nombre,
            params (string Propiedad, string Etiqueta, string? Formato)[] columnas)
        {
            var tabla = new DataGridView
            {
                Name = nombre, Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            foreach (var (propiedad, etiqueta, formato) in columnas)
            {
                var columna = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = propiedad, HeaderText = etiqueta,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                if (formato is not null)
                {
                    columna.DefaultCellStyle.Format = formato;
                    columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                tabla.Columns.Add(columna);
            }

            return tabla;
        }

        private static Button CrearBoton(string nombre, string texto) =>
            new() { Name = nombre, Text = texto, AutoSize = true, MinimumSize = new Size(80, 28) };

        private static DateTimePicker CrearFecha(string nombre, DateTime fecha) =>
            new() { Name = nombre, Format = DateTimePickerFormat.Short, Value = fecha, Width = 120 };

        private static Label CrearCifra(string nombre) =>
            new() { Name = nombre, Text = "—", AutoSize = true, ForeColor = Azul, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    }
}
