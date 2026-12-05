using TallerMecanicoApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class FrmNuevoCliente : Form
    {
        private readonly ClientesRepository repositorio = new();

        // Controles visuales
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtDireccion;
        private Button btnGuardar;
        private Button btnCancelar;

        public FrmNuevoCliente()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfaz();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Registrar Nuevo Cliente";
            this.Size = new Size(460, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);
        }

        // =========================================================================
        // DISEÑO VISUAL DEL FORMULARIO
        // =========================================================================
        private void ConstruirInterfaz()
        {
            int labelLeft = 30;
            int controlLeft = 150;
            int topActual = 30;
            int salto = 45;

            // Título de la ventana interna
            Label lblTitulo = new Label();
            lblTitulo.Text = "👤 Datos del Cliente";
            lblTitulo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(labelLeft, topActual);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            topActual += 40;

            // 1. Nombre
            CrearCampo("Nombre *:", txtNombre = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 2. Apellido
            CrearCampo("Apellido:", txtApellido = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 3. Teléfono
            CrearCampo("Teléfono *:", txtTelefono = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 4. Correo
            CrearCampo("Correo:", txtCorreo = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 5. Dirección
            CrearCampo("Dirección:", txtDireccion = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            topActual += 10;

            // Botón Guardar
            btnGuardar = new Button();
            btnGuardar.Text = "Guardar Cliente";
            btnGuardar.Location = new Point(250, topActual);
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.BackColor = Color.FromArgb(0, 123, 255); // Azul corporativo
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            // Botón Cancelar
            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(80, topActual);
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
            Label lbl = new Label();
            lbl.Text = etiqueta;
            lbl.Location = new Point(labelLeft, top);
            lbl.Size = new Size(110, 25);
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);

            textBox.Location = new Point(controlLeft, top - 2);
            textBox.Size = new Size(260, 25);
            textBox.Font = new Font("Segoe UI", 10);

            this.Controls.Add(lbl);
            this.Controls.Add(textBox);

            top += salto;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El nombre y el teléfono son obligatorios.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                repositorio.Registrar(txtNombre.Text, txtApellido.Text, txtTelefono.Text,
                    txtCorreo.Text, txtDireccion.Text);
                MessageBox.Show("¡Cliente registrado exitosamente!", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el cliente: " + ex.Message, "Error de base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
