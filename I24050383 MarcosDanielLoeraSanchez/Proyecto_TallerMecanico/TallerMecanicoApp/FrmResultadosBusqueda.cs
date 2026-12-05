using TallerMecanicoApp.Models;
using TallerMecanicoApp.Repositories;
using TallerMecanicoApp.Services;

namespace TallerMecanicoApp;

internal sealed class FrmResultadosBusqueda : Form
{
    private readonly OrdenRepository ordenes = new();
    private readonly ListBox lista = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly TextBox ficha = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical
    };
    private readonly Button btnAbrirOrden = new() { Text = "Abrir última orden", AutoSize = true };

    public FrmResultadosBusqueda(ResultadoBusqueda resultado)
    {
        Text = "Resultados de búsqueda";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(540, 375);
        MinimumSize = new Size(430, 330);
        AutoScaleMode = AutoScaleMode.Font;

        var cuerpo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        cuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
        cuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
        cuerpo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cuerpo.Controls.Add(lista, 0, 0);
        cuerpo.Controls.Add(ficha, 0, 1);

        var cerrar = new Button { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };
        var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        acciones.Controls.AddRange([btnAbrirOrden, cerrar]);
        cuerpo.Controls.Add(acciones, 0, 2);
        Controls.Add(cuerpo);
        CancelButton = cerrar;

        lista.DisplayMember = nameof(Coincidencia.Titulo);
        if (resultado.PorPlaca is Vehiculo porPlaca)
        {
            AgregarVehiculo(porPlaca);
        }

        if (resultado.PorVin is Vehiculo porVin && porVin.VehiculoId != resultado.PorPlaca?.VehiculoId)
        {
            AgregarVehiculo(porVin);
        }

        foreach (Cliente cliente in resultado.Clientes)
        {
            lista.Items.Add(new Coincidencia($"Cliente · {cliente.NombreCompleto} (#{cliente.ClienteId})",
                $"""
                Cliente #{cliente.ClienteId}
                Nombre: {cliente.NombreCompleto}
                Teléfono: {cliente.Telefono}
                Correo: {cliente.Correo ?? "—"}
                Dirección: {cliente.Direccion ?? "—"}
                """));
        }

        lista.SelectedIndexChanged += (_, _) => MostrarFicha();
        btnAbrirOrden.Click += BtnAbrirOrden_Click;
        lista.SelectedIndex = 0;
    }

    public bool HayCambios { get; private set; }

    private void AgregarVehiculo(Vehiculo vehiculo)
    {
        lista.Items.Add(new Coincidencia($"Vehículo · {vehiculo.Descripcion}",
            $"""
            Vehículo #{vehiculo.VehiculoId}
            Placa: {vehiculo.Placa}
            Vehículo: {vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Anio})
            VIN: {vehiculo.Vin ?? "—"}
            Color: {vehiculo.Color ?? "—"}
            Cliente: #{vehiculo.ClienteId}
            """, vehiculo.VehiculoId));
    }

    private void MostrarFicha()
    {
        var seleccion = lista.SelectedItem as Coincidencia;
        ficha.Text = seleccion?.Ficha.ReplaceLineEndings() ?? "";
        btnAbrirOrden.Enabled = seleccion?.VehiculoId is not null;
    }

    private void BtnAbrirOrden_Click(object? sender, EventArgs e)
    {
        if (lista.SelectedItem is not Coincidencia { VehiculoId: int vehiculoId })
        {
            return;
        }

        try
        {
            if (ordenes.ObtenerUltimaOrdenDeVehiculo(vehiculoId) is not int ordenId)
            {
                MessageBox.Show(this, "Este vehículo todavía no tiene órdenes registradas.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var detalle = new FrmDetalleOrden(ordenId);
            detalle.ShowDialog(this);
            HayCambios |= detalle.HayCambios;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "No se pudo abrir la orden: " + ex.Message, Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private sealed record Coincidencia(string Titulo, string Ficha, int? VehiculoId = null);
}
