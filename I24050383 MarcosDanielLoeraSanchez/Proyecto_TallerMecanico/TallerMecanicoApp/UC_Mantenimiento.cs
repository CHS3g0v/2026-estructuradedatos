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
    public partial class UC_Mantenimiento : UserControl
    {
        private readonly MantenimientoRepository repositorio = new();
        

        private Label lblTitulo;
        private TextBox txtBuscarMantenimiento;
        private Button btnNuevoMantenimiento;
        private DataGridView dgvMantenimiento;

        public UC_Mantenimiento()
        {
            InitializeComponent();
            ConstruirInterfazMantenimiento();
            CargarMantenimiento("");
        }

        // =========================================================================
        // DISEÑO VISUAL PROGRAMÁTICO
        // =========================================================================
        private void ConstruirInterfazMantenimiento()
        {
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

       
            lblTitulo = new Label();
            lblTitulo.Text = "⚙️ Catálogo de Mantenimiento Preventivo";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

        
            txtBuscarMantenimiento = new TextBox();
            txtBuscarMantenimiento.Location = new Point(30, 75);
            txtBuscarMantenimiento.Size = new Size(350, 30);
            txtBuscarMantenimiento.Font = new Font("Segoe UI", 11);
            txtBuscarMantenimiento.PlaceholderText = "🔎 Buscar por Marca, Modelo o Servicio...";
            txtBuscarMantenimiento.TextChanged += TxtBuscarMantenimiento_TextChanged;
            this.Controls.Add(txtBuscarMantenimiento);

       
            btnNuevoMantenimiento = new Button();
            btnNuevoMantenimiento.Text = "+ NUEVO SERVICIO";
            btnNuevoMantenimiento.Location = new Point(this.Width - 210, 70);
            btnNuevoMantenimiento.Size = new Size(180, 40);
            btnNuevoMantenimiento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoMantenimiento.BackColor = Color.FromArgb(23, 162, 184);
            btnNuevoMantenimiento.ForeColor = Color.White;
            btnNuevoMantenimiento.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoMantenimiento.FlatStyle = FlatStyle.Flat;
            btnNuevoMantenimiento.Cursor = Cursors.Hand;
            btnNuevoMantenimiento.Click += BtnNuevoMantenimiento_Click;
            this.Controls.Add(btnNuevoMantenimiento);

     
            dgvMantenimiento = new DataGridView();
            dgvMantenimiento.Location = new Point(30, 135);
            dgvMantenimiento.Size = new Size(this.Width - 60, this.Height - 165);
            dgvMantenimiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMantenimiento.BackgroundColor = Color.White;
            DataGridViewHelper.Configurar(dgvMantenimiento,
                ("Servicio Sugerido", 155, 44f), ("Refacciones Requeridas", 180, 56f));
            dgvMantenimiento.ReadOnly = true;
            dgvMantenimiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(dgvMantenimiento);
        }

        // =========================================================================
        // CONSULTA DE BASE DE DATOS Y EVENTOS
        // =========================================================================
        private void CargarMantenimiento(string filtro)
        {
            try
            {
                dgvMantenimiento.DataSource = repositorio.BuscarReglas(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el catálogo de mantenimiento: " + ex.Message, "Error de Conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TxtBuscarMantenimiento_TextChanged(object sender, EventArgs e)
        {
            CargarMantenimiento(txtBuscarMantenimiento.Text.Trim());
        }

        private void BtnNuevoMantenimiento_Click(object sender, EventArgs e)
        {
            using (FrmNuevoMantenimiento frm = new FrmNuevoMantenimiento())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarMantenimiento("");
                }
            }
        }
    }
}
