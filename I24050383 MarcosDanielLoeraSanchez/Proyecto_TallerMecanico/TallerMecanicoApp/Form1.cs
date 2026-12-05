using System;
using System.Data;
using TallerMecanicoApp.Repositories;
using System.Drawing;
using System.Windows.Forms;
using TallerMecanicoApp.Helpers;
using TallerMecanicoApp.Services;

namespace TallerMecanicoApp
{
    public partial class Form1 : Form
    {
        private readonly OrdenRepository ordenes = new();
        private IndiceBusquedaGlobal? indiceBusqueda;
        private int versionCatalogos;
        private bool buscando;

        public Form1()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfazVisual();
            CargarDashboard();
        }


        private Panel pnlMenu;
        private Panel pnlHeader;
        private Panel pnlContenido;
        private TextBox txtBuscadorGlobal;
        private Button btnNuevaEntrada;
        private DataGridView? dgvOrdenesActivas;

        private Label? lblCountAutos;
        private Label? lblCountHoy;
        private Label? lblCountListos;

        

        private void ConfigurarVentana()
        {
            this.Text = "AutoFix - Sistema de Taller Mecánico";
            this.Size = new Size(1280, 720);
            this.MinimumSize = new Size(1024, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
        }

        
        private void ConstruirInterfazVisual()
        {
            //MENU DE NAVEGACION
            pnlMenu = new Panel();
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 220;
            pnlMenu.BackColor = Color.FromArgb(30, 35, 45);

            Label lblLogo = new Label();
            lblLogo.Text = "🛠️ AutoFix Pro";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 70;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            pnlMenu.Controls.Add(lblLogo);

            // Botones del Menú Lateral
            CrearBotonMenu(pnlMenu, "🏠  Dashboard", 80);
            CrearBotonMenu(pnlMenu, "📝  Órdenes", 130);
            CrearBotonMenu(pnlMenu, "🚗  Vehículos", 180);
            CrearBotonMenu(pnlMenu, "👥  Clientes", 230);
            CrearBotonMenu(pnlMenu, "🛠️  Mantenimiento", 280);
            CrearBotonMenu(pnlMenu, "📦  Inventario", 330);
            CrearBotonMenu(pnlMenu, "📊  Reportes", 380);

            // 2. PANEL SUPERIOR
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = Color.White;

            // Buscador Global
            txtBuscadorGlobal = new TextBox();
            txtBuscadorGlobal.Name = nameof(txtBuscadorGlobal);
            txtBuscadorGlobal.Location = new Point(30, 20);
            txtBuscadorGlobal.Size = new Size(350, 30);
            txtBuscadorGlobal.Font = new Font("Segoe UI", 11);
            txtBuscadorGlobal.PlaceholderText = "🔎 Buscar por Placa, VIN o Teléfono...";
            txtBuscadorGlobal.KeyDown += TxtBuscadorGlobal_KeyDown;
            pnlHeader.Controls.Add(txtBuscadorGlobal);

            // Botón Nueva Entrada
            btnNuevaEntrada = new Button();
            btnNuevaEntrada.Text = "+ NUEVA ENTRADA";
            btnNuevaEntrada.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaEntrada.Location = new Point(pnlHeader.Width - 210, 15);
            btnNuevaEntrada.Size = new Size(180, 40);
            btnNuevaEntrada.BackColor = Color.FromArgb(40, 167, 69); // Verde éxito
            btnNuevaEntrada.ForeColor = Color.White;
            btnNuevaEntrada.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevaEntrada.FlatStyle = FlatStyle.Flat;
            btnNuevaEntrada.Cursor = Cursors.Hand;
            btnNuevaEntrada.Click += BtnNuevaEntrada_Click;
            pnlHeader.Controls.Add(btnNuevaEntrada);

            // PANEL CENTRAL 
            pnlContenido = new Panel();
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.BackColor = Color.FromArgb(240, 243, 246);

            // Agregar los paneles principales al Formulario
            this.Controls.Add(pnlContenido);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlMenu);
        }

        // Método para crear los botones del menú de un lado
        private void CrearBotonMenu(Panel panel, string texto, int top)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Location = new Point(10, top);
            btn.Size = new Size(200, 40);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.LightGray;
            btn.Font = new Font("Segoe UI", 10);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;
            panel.Controls.Add(btn);
            btn.Click += BtnMenu_Click;
        }

        // Metodo para crear las tarjetas visuales del Dashboard (KPIs creo)
        private Panel CrearTarjetaKPI(string titulo, out Label lblValor, int left, int top, Color colorBorde)
        {
            Panel tarjeta = new Panel();
            tarjeta.Location = new Point(left, top);
            tarjeta.Size = new Size(220, 90);
            tarjeta.BackColor = Color.White;
            tarjeta.BorderStyle = BorderStyle.FixedSingle;

            // Linea de color a la izquierda
            Panel barraColor = new Panel();
            barraColor.Dock = DockStyle.Left;
            barraColor.Width = 6;
            barraColor.BackColor = colorBorde;
            tarjeta.Controls.Add(barraColor);

            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Size = new Size(180, 20);
            lblTitulo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DimGray;
            tarjeta.Controls.Add(lblTitulo);

            lblValor = new Label();
            lblValor.Text = "—";
            lblValor.Location = new Point(20, 40);
            lblValor.Size = new Size(180, 35);
            lblValor.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblValor.ForeColor = Color.Black;
            tarjeta.Controls.Add(lblValor);

            return tarjeta;
        }

        private void CargarDashboard()
        {
            LimpiarPanelPrincipal();
            // Resumen superior
            Panel tarjeta1 = CrearTarjetaKPI("Autos en Taller", out lblCountAutos, 30, 20, Color.FromArgb(0, 123, 255));
            Panel tarjeta2 = CrearTarjetaKPI("Entradas Hoy", out lblCountHoy, 270, 20, Color.FromArgb(40, 167, 69));
            Panel tarjeta3 = CrearTarjetaKPI("Listos para Entrega", out lblCountListos, 510, 20, Color.FromArgb(255, 193, 7));
            pnlContenido.Controls.Add(tarjeta1);
            pnlContenido.Controls.Add(tarjeta2);
            pnlContenido.Controls.Add(tarjeta3);
            var lblOrdenes = new Label
            {
                Text = "Órdenes activas · Doble clic o Enter para abrir el detalle",
                Location = new Point(30, 118),
                AutoSize = true
            };
            pnlContenido.Controls.Add(lblOrdenes);

            dgvOrdenesActivas = new DataGridView();
            dgvOrdenesActivas.Location = new Point(30, 140);
            dgvOrdenesActivas.Size = new Size(pnlContenido.Width - 60, pnlContenido.Height - 170);
            dgvOrdenesActivas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrdenesActivas.BackgroundColor = Color.White;
            DataGridViewHelper.Configurar(dgvOrdenesActivas,
                ("Vehículo", 135, 30f), ("Dueño", 110, 23f), ("Falla Reportada", 170, 47f));
            dgvOrdenesActivas.ReadOnly = true;
            dgvOrdenesActivas.AllowUserToAddRows = false;
            dgvOrdenesActivas.MultiSelect = false;
            dgvOrdenesActivas.CellDoubleClick += (_, e) => AbrirOrdenActiva(e.RowIndex);
            dgvOrdenesActivas.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && dgvOrdenesActivas?.CurrentRow is DataGridViewRow fila)
                {
                    e.SuppressKeyPress = true;
                    AbrirOrdenActiva(fila.Index);
                }
            };
            dgvOrdenesActivas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            pnlContenido.Controls.Add(dgvOrdenesActivas);
            CargarDatosDashboard();
        }



        //FUNCION DE LOS BOTONES DE MENU LATERAL

        private void BtnMenu_Click(object? sender, EventArgs e)
        {
            if (sender is not Button boton)
            {
                return;
            }

            string texto = boton.Text;
            if (texto.Contains("Dashboard"))
            {
                CargarDashboard();
            }
            else if (texto.Contains("Órdenes"))
            {
                MostrarVista(() => new UC_Ordenes());
            }
            else if (texto.Contains("Vehículos"))
            {
                MostrarVista(() => new UC_Vehiculos());
            }
            else if (texto.Contains("Clientes"))
            {
                MostrarVista(() => new UC_Clientes());
            }
            else if (texto.Contains("Mantenimiento"))
            {
                MostrarVista(() => new UC_Mantenimiento());
            }
            else if (texto.Contains("Inventario"))
            {
                MostrarVista(() => new UC_Inventario());
            }
            else if (texto.Contains("Reportes"))
            {
                MostrarVista(() => new UC_Reportes());
            }
        }

        private void MostrarVista(Func<UserControl> crearVista)
        {
            LimpiarPanelPrincipal();
            UserControl vista = crearVista();
            if (vista is UC_Clientes clientes)
            {
                clientes.DatosModificados += (_, _) => InvalidarIndiceBusqueda();
            }
            else if (vista is UC_Vehiculos vehiculos)
            {
                vehiculos.DatosModificados += (_, _) => InvalidarIndiceBusqueda();
            }

            vista.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(vista);
        }

        private void LimpiarPanelPrincipal()
        {
            // Dispose retira el control de su padre. Recorremos una copia de la colección.
            foreach (Control control in pnlContenido.Controls.Cast<Control>().ToArray())
            {
                control.Dispose();
            }

            pnlContenido.Controls.Clear();
            dgvOrdenesActivas = null;
            lblCountAutos = null;
            lblCountHoy = null;
            lblCountListos = null;
        }

        private void CargarDatosDashboard()
        {
            if (dgvOrdenesActivas is null || lblCountAutos is null || lblCountHoy is null || lblCountListos is null)
            {
                return;
            }

            try
            {
                DatosDashboard datos = ordenes.ObtenerDashboard();
                lblCountAutos.Text = datos.AutosEnTaller.ToString();
                lblCountHoy.Text = datos.EntradasHoy.ToString();
                lblCountListos.Text = datos.ListosParaEntrega.ToString();
                dgvOrdenesActivas.DataSource = datos.OrdenesActivas;
            }
            catch (Exception ex)
            {
                lblCountAutos.Text = lblCountHoy.Text = lblCountListos.Text = "—";
                dgvOrdenesActivas.DataSource = null;
                MessageBox.Show("No se pudieron cargar los datos del dashboard: " + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void AbrirOrdenActiva(int indice)
        {
            if (dgvOrdenesActivas is not DataGridView tabla || indice < 0 || indice >= tabla.Rows.Count ||
                tabla.Rows[indice].DataBoundItem is not DataRowView fila || fila["ID Orden"] is not int ordenId)
            {
                return;
            }

            using var detalle = new FrmDetalleOrden(ordenId);
            detalle.ShowDialog(this);
            if (detalle.HayCambios)
            {
                CargarDatosDashboard();
            }
        }

        private async void TxtBuscadorGlobal_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            string consulta = txtBuscadorGlobal.Text.Trim();
            if (buscando || consulta.Length == 0)
            {
                return;
            }

            buscando = true;
            try
            {
                while (indiceBusqueda is null)
                {
                    int version = versionCatalogos;
                    var cargado = await Task.Run(() => new IndiceBusquedaGlobal(
                        new VehiculosRepository().ObtenerParaBusqueda(), new ClientesRepository().ObtenerParaBusqueda()));
                    if (IsDisposed || Disposing)
                    {
                        return;
                    }

                    if (version == versionCatalogos)
                    {
                        indiceBusqueda = cargado;
                    }
                }

                var resultado = indiceBusqueda.Buscar(consulta);
                if (!resultado.TieneCoincidencias)
                {
                    MessageBox.Show(this, "No se encontraron coincidencias para la placa, VIN o teléfono indicado.",
                        "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var dialogo = new FrmResultadosBusqueda(resultado);
                dialogo.ShowDialog(this);
                if (dialogo.HayCambios)
                {
                    RefrescarVistaDeOrdenes();
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show(this, "No se pudo completar la búsqueda: " + ex.Message,
                        "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                buscando = false;
            }
        }

        private void InvalidarIndiceBusqueda()
        {
            indiceBusqueda = null;
            versionCatalogos++;
        }

        private void RefrescarVistaDeOrdenes()
        {
            if (pnlContenido.Controls.OfType<UC_Ordenes>().FirstOrDefault() is UC_Ordenes vistaOrdenes)
            {
                vistaOrdenes.CargarOrdenes();
            }
            else
            {
                CargarDatosDashboard();
            }
        }

        private void BtnNuevaEntrada_Click(object? sender, EventArgs e)
        {
            using var formulario = new FrmNuevaEntrada();
            DialogResult resultado = formulario.ShowDialog(this);
            // El alta exprés puede crear un vehículo aunque el usuario cancele la orden.
            InvalidarIndiceBusqueda();
            if (resultado == DialogResult.OK)
            {
                RefrescarVistaDeOrdenes();
            }
        }

    }
}
