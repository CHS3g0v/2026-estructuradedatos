using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TallerMecanicoApp.Helpers;

internal static class DataGridViewHelper
{
    private static readonly Regex Palabras = new(@"\S+", RegexOptions.CultureInvariant);
    private static readonly Size AnchoSinLimite = new(int.MaxValue, int.MaxValue);

    // Registrar una vez por tabla. Las columnas automáticas pueden regenerarse al cambiar DataSource.
    public static void Configurar(DataGridView tabla,
        params (string Campo, int AnchoMinimo, float Peso)[] columnasFlexibles)
    {
        var flexibles = columnasFlexibles.ToDictionary(columna => columna.Campo, StringComparer.OrdinalIgnoreCase);

        tabla.RowHeadersVisible = false;
        tabla.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        tabla.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        AjustarColumnas();
        tabla.DataBindingComplete += (_, _) => AjustarColumnas();
        tabla.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && e.Value is string texto && e.CellStyle is { } estilo &&
                tabla.Columns[e.ColumnIndex] is { AutoSizeMode: DataGridViewAutoSizeColumnMode.Fill } columna)
            {
                // WordBreak de WinForms separa palabras, pero no corta una palabra más ancha que la celda.
                int disponible = Math.Max(1, columna.Width - estilo.Padding.Horizontal - 6);
                Font fuente = estilo.Font ?? tabla.Font;
                if (Medir(texto, fuente) > disponible &&
                    CortarPalabrasAnchas(texto, fuente, disponible) is string ajustado)
                {
                    e.Value = ajustado;
                    e.FormattingApplied = true;
                }
            }
        };

        void AjustarColumnas()
        {
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                string campo = string.IsNullOrEmpty(columna.DataPropertyName)
                    ? columna.Name
                    : columna.DataPropertyName;

                if (flexibles.TryGetValue(campo, out var ajuste))
                {
                    columna.MinimumWidth = ajuste.AnchoMinimo;
                    columna.FillWeight = ajuste.Peso;
                    columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                else
                {
                    columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
        }
    }

    private static string? CortarPalabrasAnchas(string texto, Font fuente, int ancho)
    {
        StringBuilder? resultado = null;
        int copiadoHasta = 0;
        foreach (var coincidencia in Palabras.EnumerateMatches(texto))
        {
            ReadOnlySpan<char> palabra = texto.AsSpan(coincidencia.Index, coincidencia.Length);
            if (Medir(palabra, fuente) <= ancho)
            {
                continue;
            }

            resultado ??= new StringBuilder(texto.Length);
            resultado.Append(texto.AsSpan(copiadoHasta, coincidencia.Index - copiadoHasta));
            AgregarPalabraEnLineas(resultado, palabra, fuente, ancho);
            copiadoHasta = coincidencia.Index + coincidencia.Length;
        }

        return resultado?.Append(texto.AsSpan(copiadoHasta)).ToString();
    }

    private static void AgregarPalabraEnLineas(StringBuilder resultado, ReadOnlySpan<char> palabra, Font fuente, int ancho)
    {
        // Cortar entre grafemas mantiene los caracteres combinados en la misma línea.
        int[] inicios = StringInfo.ParseCombiningCharacters(palabra.ToString());
        int inicio = 0;
        while (inicio < inicios.Length)
        {
            int primero = inicio + 1;
            int ultimo = inicios.Length;
            while (primero < ultimo)
            {
                int medio = primero + (ultimo - primero + 1) / 2;
                int fin = medio == inicios.Length ? palabra.Length : inicios[medio];
                if (Medir(palabra[inicios[inicio]..fin], fuente) <= ancho)
                {
                    primero = medio;
                }
                else
                {
                    ultimo = medio - 1;
                }
            }

            int finLinea = primero == inicios.Length ? palabra.Length : inicios[primero];
            resultado.Append(palabra[inicios[inicio]..finLinea]);
            inicio = primero;
            if (inicio < inicios.Length)
            {
                resultado.AppendLine();
            }
        }
    }

    private static int Medir(ReadOnlySpan<char> texto, Font fuente) =>
        TextRenderer.MeasureText(texto, fuente, AnchoSinLimite,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
}
