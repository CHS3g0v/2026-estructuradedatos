using TallerMecanicoApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TallerMecanicoApp.Models;
using TallerMecanicoApp.Services;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class FrmNuevaEntrada : Form
    {
        private readonly VehiculosRepository vehiculos = new();
        private readonly OrdenRepository ordenes = new();
        private readonly MantenimientoRepository mantenimiento = new();

        private List<(ReglaMantenimiento Regla, ServicioRealizado? UltimoServicio)>? planPreventivo;
        private int? vehiculoDelPlan;
        private bool cargandoVehiculos;

        // Controles visuales del formulario
        private ComboBox cmbVehiculos;
        private TextBox txtKilometraje;
        private TextBox txtFallaReportada;
        private ComboBox cmbEstado;
        private Button btnNuevoAutoExpress; // ➕ Botón rápido para nuevo auto
        private Button btnGuardar;
        private Button btnCancelar;

        // Panel y Label para mostrar las recomendaciones automáticas de la BD
        private Label lblRecomendacionTitulo;
        private TextBox txtRecomendacionContenido = null!;

        public FrmNuevaEntrada()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfazFormulario();
            CargarVehiculosCombo();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Registrar Nueva Entrada al Taller";
            this.Size = new Size(550, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);
        }

        // =========================================================================
        // DISEÑO VISUAL DEL FORMULARIO DE NUEVA ENTRADA
        // =========================================================================
        private void ConstruirInterfazFormulario()
        {
            int labelLeft = 30;
            int controlLeft = 180;
            int topActual = 30;
            int salto = 55;

            // 1. Vehículo (ComboBox desplegable)
            Label lblVehiculo = CrearLabel("Vehículo:", labelLeft, topActual);
            cmbVehiculos = new ComboBox();
            cmbVehiculos.Location = new Point(controlLeft, topActual - 3);
            cmbVehiculos.Size = new Size(310, 30);
            cmbVehiculos.Font = new Font("Segoe UI", 10);
            cmbVehiculos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculos.SelectedIndexChanged += CmbVehiculos_SelectedIndexChanged;
            this.Controls.Add(lblVehiculo);
            this.Controls.Add(cmbVehiculos);

            topActual += salto;

            // ➕ Botón rápido para agregar vehículo al vuelo
            btnNuevoAutoExpress = new Button();
            btnNuevoAutoExpress.Text = "➕";
            btnNuevoAutoExpress.Location = new Point(controlLeft + 265, topActual - 4);
            btnNuevoAutoExpress.Size = new Size(45, 31);
            btnNuevoAutoExpress.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoAutoExpress.BackColor = Color.FromArgb(0, 123, 255);
            btnNuevoAutoExpress.ForeColor = Color.White;
            btnNuevoAutoExpress.FlatStyle = FlatStyle.Flat;
            btnNuevoAutoExpress.Cursor = Cursors.Hand;
            btnNuevoAutoExpress.Click += BtnNuevoAutoExpress_Click;
            btnNuevoAutoExpress.AccessibleName = "Registrar nuevo vehículo";

            this.Controls.Add(btnNuevoAutoExpress);

            topActual += salto;

            // 2. Kilometraje de Entrada
            Label lblKm = CrearLabel("Kilometraje:", labelLeft, topActual);
            txtKilometraje = new TextBox();
            txtKilometraje.Location = new Point(controlLeft, topActual - 3);
            txtKilometraje.Size = new Size(310, 30);
            txtKilometraje.Font = new Font("Segoe UI", 10);
            txtKilometraje.TextChanged += TxtKilometraje_TextChanged; // Para refrescar recomendaciones en tiempo real
            this.Controls.Add(lblKm);
            this.Controls.Add(txtKilometraje);

            topActual += salto;

            // 3. Falla Reportada (Multiline TextBox)
            Label lblFalla = CrearLabel("Falla Reportada:", labelLeft, topActual);
            txtFallaReportada = new TextBox();
            txtFallaReportada.Location = new Point(controlLeft, topActual - 3);
            txtFallaReportada.Size = new Size(310, 80);
            txtFallaReportada.Font = new Font("Segoe UI", 10);
            txtFallaReportada.Multiline = true;
            this.Controls.Add(lblFalla);
            this.Controls.Add(txtFallaReportada);

            topActual += salto + 35; // Espacio extra por ser multilínea

            // 4. Estado Inicial de la Orden
            Label lblEstado = CrearLabel("Estado Inicial:", labelLeft, topActual);
            cmbEstado = new ComboBox();
            cmbEstado.Location = new Point(controlLeft, topActual - 3);
            cmbEstado.Size = new Size(310, 30);
            cmbEstado.Font = new Font("Segoe UI", 10);
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.Add(EstadoOrden.Recibido.AValorSql());
            cmbEstado.SelectedIndex = 0;
            cmbEstado.Enabled = false;
            this.Controls.Add(lblEstado);
            this.Controls.Add(cmbEstado);

            topActual += salto;

            // 5. CAJA DE RECOMENDACIÓN AUTOMÁTICA (SQL Server integration)
            Panel pnlRecomendacion = new Panel();
            pnlRecomendacion.Location = new Point(30, topActual);
            pnlRecomendacion.Size = new Size(460, 125);
            pnlRecomendacion.BackColor = Color.FromArgb(255, 243, 205); // Tono alerta suave (amarillo claro)
            pnlRecomendacion.BorderStyle = BorderStyle.FixedSingle;

            lblRecomendacionTitulo = new Label();
            lblRecomendacionTitulo.Text = "💡 Recomendación de Mantenimiento Preventivo:";
            lblRecomendacionTitulo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblRecomendacionTitulo.ForeColor = Color.FromArgb(133, 100, 4);
            lblRecomendacionTitulo.Location = new Point(10, 8);
            lblRecomendacionTitulo.Size = new Size(440, 20);
            pnlRecomendacion.Controls.Add(lblRecomendacionTitulo);

            txtRecomendacionContenido = new TextBox
            {
                Text = "Seleccione un vehículo e ingrese el kilometraje.",
                AccessibleName = "Avisos de mantenimiento preventivo",
                Location = new Point(10, 31),
                Size = new Size(438, 82),
                Font = new Font("Segoe UI", 9),
                BackColor = pnlRecomendacion.BackColor,
                ForeColor = Color.FromArgb(51, 51, 51),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };
            pnlRecomendacion.Controls.Add(txtRecomendacionContenido);

            this.Controls.Add(pnlRecomendacion);

            topActual += 140;

            // 6. Botones de Acción (Guardar y Cancelar)
            btnGuardar = new Button();
            btnGuardar.Text = "Registrar Entrada";
            btnGuardar.Location = new Point(280, topActual);
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.BackColor = Color.FromArgb(40, 167, 69);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(110, topActual);
            btnCancelar.Size = new Size(150, 40);
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancelar);
        }

        private Label CrearLabel(string texto, int left, int top)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Location = new Point(left, top);
            lbl.Size = new Size(140, 25);
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);
            return lbl;
        }

        private void CargarVehiculosCombo(int seleccionarVehiculoId = -1)
        {
            cargandoVehiculos = true;
            try
            {
                cmbVehiculos.DisplayMember = "Descripcion";
                cmbVehiculos.ValueMember = "VehiculoID";
                cmbVehiculos.DataSource = vehiculos.ObtenerParaSeleccion();
                if (seleccionarVehiculoId > 0)
                {
                    cmbVehiculos.SelectedValue = seleccionarVehiculoId;
                }
                else
                {
                    cmbVehiculos.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                cmbVehiculos.DataSource = null;
                MessageBox.Show("Error al cargar los vehículos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                cargandoVehiculos = false;
                vehiculoDelPlan = null;
                planPreventivo = null;
            }

            VerificarRecomendacionMantenimiento();
        }

        // ➕ Evento del botón exprés para registrar un vehículo nuevo al vuelo
        private void BtnNuevoAutoExpress_Click(object? sender, EventArgs e)
        {
            using (FrmRegistroExpress frmExpress = new FrmRegistroExpress())
            {
                if (frmExpress.ShowDialog() == DialogResult.OK)
                {
                    // Recargamos el combo y seleccionamos automáticamente el ID del nuevo auto creado
                    int nuevoID = frmExpress.UltimoVehiculoIDCreado;
                    CargarVehiculosCombo(nuevoID);
                }
            }
        }

        private void VerificarRecomendacionMantenimiento()
        {
            if (cargandoVehiculos)
            {
                return;
            }

            if (cmbVehiculos.SelectedValue is not int vehiculoId ||
                !int.TryParse(txtKilometraje.Text.Trim(), out int kilometraje) || kilometraje < 0)
            {
                txtRecomendacionContenido.Text = "Seleccione un vehículo e ingrese un kilometraje mayor o igual a cero.";
                return;
            }

            try
            {
                if (vehiculoDelPlan != vehiculoId || planPreventivo is null)
                {
                    planPreventivo = mantenimiento.ObtenerPlan(vehiculoId);
                    vehiculoDelPlan = vehiculoId;
                }

                if (planPreventivo.Count == 0)
                {
                    txtRecomendacionContenido.Text = "No hay reglas de mantenimiento para la marca y el modelo del vehículo.";
                    return;
                }

                var avisos = ServicioMantenimientoPreventivo.Evaluar(planPreventivo, kilometraje);
                txtRecomendacionContenido.Text = avisos.Count == 0
                    ? "No hay servicios próximos ni vencidos a este kilometraje."
                    : string.Join(Environment.NewLine + Environment.NewLine, avisos.Select(FormatearAviso));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                txtRecomendacionContenido.Text = "No se pudieron consultar las recomendaciones de mantenimiento.";
            }
        }

        private static string FormatearAviso(AvisoMantenimiento aviso)
        {
            long restantes = aviso.KilometrosRestantes;
            string estado = restantes switch
            {
                < 0 => $"Vencido hace {-restantes:N0} km",
                0 => "Vence ahora",
                _ => $"Próximo en {restantes:N0} km"
            };
            string historial = aviso.TieneHistorial ? "" : " · Sin historial, calculado desde 0 km";
            return $"{estado}: {aviso.Regla.ServicioSugerido} (objetivo: {aviso.KilometrajeObjetivo:N0} km){historial}" +
                $"{Environment.NewLine}Refacciones: {aviso.Regla.RefaccionesRequeridas}";
        }

        private void CmbVehiculos_SelectedIndexChanged(object? sender, EventArgs e)
        {
            VerificarRecomendacionMantenimiento();
        }

        private void TxtKilometraje_TextChanged(object? sender, EventArgs e)
        {
            VerificarRecomendacionMantenimiento();
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbVehiculos.SelectedValue is not int vehiculoId || cmbEstado.SelectedItem is not string estado ||
                string.IsNullOrWhiteSpace(txtFallaReportada.Text))
            {
                MessageBox.Show("Seleccione el vehículo y el estado, y capture la falla reportada.",
                    "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKilometraje.Text.Trim(), out int kilometraje) || kilometraje < 0)
            {
                MessageBox.Show("El kilometraje debe ser un número entero mayor o igual a cero.",
                    "Kilometraje no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ordenes.RegistrarEntrada(vehiculoId, kilometraje, txtFallaReportada.Text,
                    EstadoOrdenSql.DesdeValorSql(estado));
                MessageBox.Show("¡Orden de servicio registrada exitosamente!", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la orden: " + ex.Message, "Error de base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
