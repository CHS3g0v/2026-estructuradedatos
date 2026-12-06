using TallerMecanicoApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TallerMecanicoApp.Models;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class FrmRegistroExpress : Form
    {
        private readonly ClientesRepository clientes = new();
        private readonly VehiculosRepository vehiculos = new();
        public int UltimoVehiculoIDCreado { get; private set; } = -1;

        private ComboBox cmbClientes;
        private TextBox txtPlaca, txtMarca, txtModelo, txtAnio, txtColor, txtVin;
        private Button btnGuardar;

        public FrmRegistroExpress()
        {
            InitializeComponent();
            this.Text = "Registro Rápido de Vehículo";
            this.Size = new Size(450, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);

            ConstruirUI();
            CargarClientesCombo();
        }

        private void ConstruirUI()
        {
            int top = 20;
            CrearCampo("Cliente ID:", cmbClientes = new ComboBox(), ref top);
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;

            CrearCampo("Placa:", txtPlaca = new TextBox(), ref top);
            CrearCampo("Marca:", txtMarca = new TextBox(), ref top);
            CrearCampo("Modelo:", txtModelo = new TextBox(), ref top);
            CrearCampo("Año:", txtAnio = new TextBox(), ref top);
            CrearCampo("Color:", txtColor = new TextBox(), ref top);
            CrearCampo("VIN:", txtVin = new TextBox(), ref top);

            btnGuardar = new Button() { Text = "Guardar y Seleccionar", Location = new Point(140, top + 15), Size = new Size(180, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);
        }

        private void CrearCampo(string etiqueta, Control control, ref int top)
        {
            Label lbl = new Label() { Text = etiqueta, Location = new Point(30, top), Size = new Size(100, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            control.Location = new Point(140, top - 2);
            control.Size = new Size(250, 25);
            this.Controls.Add(lbl);
            this.Controls.Add(control);
            top += 40;
        }

        private void CargarClientesCombo()
        {
            try
            {
                cmbClientes.DisplayMember = "NombreCompleto";
                cmbClientes.ValueMember = "ClienteID";
                cmbClientes.DataSource = clientes.ObtenerParaSeleccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue is not int clienteId ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) || string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Complete los campos obligatorios (Cliente, Placa, Marca).", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAnio.Text.Trim(), out int anio) || !Vehiculo.EsAnioValidoParaRegistro(anio))
            {
                MessageBox.Show($"Capture un año entre {Vehiculo.AnioMinimoRegistro} y {Vehiculo.AnioMaximoRegistro}.",
                    "Año no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UltimoVehiculoIDCreado = vehiculos.Registrar(clienteId, txtPlaca.Text, txtMarca.Text,
                    txtModelo.Text, anio, txtColor.Text, txtVin.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el vehículo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
