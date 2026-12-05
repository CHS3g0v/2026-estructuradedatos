using TallerMecanicoApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class FrmNuevoMantenimiento : Form
    {
        private readonly MantenimientoRepository repositorio = new();

        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtKilometraje;
        private TextBox txtServicio;
        private TextBox txtRefacciones;
        private Button btnGuardar;
        private Button btnCancelar;

        public FrmNuevoMantenimiento()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfaz();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Registrar Parámetro de Mantenimiento Preventivo";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);
        }

        private void ConstruirInterfaz()
        {
            int labelLeft = 30;
            int controlLeft = 170;
            int topActual = 30;
            int salto = 45;

            // 1. Marca
            CrearCampo("Marca *:", txtMarca = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 2. Modelo
            CrearCampo("Modelo *:", txtModelo = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 3. Kilometraje Intervalo
            CrearCampo("Intervalo (KM) *:", txtKilometraje = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 4. Servicio Sugerido
            CrearCampo("Servicio Sugerido *:", txtServicio = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 5. Refacciones Requeridas (Multiline)
            Label lblRef = new Label() { Text = "Refacciones *:", Location = new Point(labelLeft, topActual), Size = new Size(130, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtRefacciones = new TextBox() { Location = new Point(controlLeft, topActual - 2), Size = new Size(270, 70), Multiline = true, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(lblRef);
            this.Controls.Add(txtRefacciones);

            topActual += 90;

            // Botones de acción
            btnGuardar = new Button();
            btnGuardar.Text = "Guardar Regla";
            btnGuardar.Location = new Point(280, topActual);
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.BackColor = Color.FromArgb(23, 162, 184);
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

        private void CrearCampo(string etiqueta, TextBox textBox, int labelLeft, int controlLeft, ref int top, int salto)
        {
            Label lbl = new Label() { Text = etiqueta, Location = new Point(labelLeft, top), Size = new Size(130, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            textBox.Location = new Point(controlLeft, top - 2);
            textBox.Size = new Size(270, 25);
            textBox.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lbl);
            this.Controls.Add(textBox);
            top += salto;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtServicio.Text) || string.IsNullOrWhiteSpace(txtRefacciones.Text))
            {
                MessageBox.Show("Por favor complete todos los campos requeridos.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKilometraje.Text.Trim(), out int intervalo) || intervalo <= 0)
            {
                MessageBox.Show("El intervalo debe ser un número entero mayor que cero.", "Intervalo no válido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                repositorio.RegistrarRegla(txtMarca.Text, txtModelo.Text, intervalo,
                    txtServicio.Text, txtRefacciones.Text);
                MessageBox.Show("¡Regla de mantenimiento registrada exitosamente!", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en el catálogo: " + ex.Message, "Error de base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
