using System.Globalization;
using System.Text;

namespace ErpAlmacen;

/// <summary>Punto de entrada: menús y lectura de opciones. No contiene lógica de negocio.</summary>
public class Program
{
    private static AlmacenService? _servicio;

    // IniciarServicio garantiza que el servicio existe antes de mostrar el menú.
    private static AlmacenService Servicio => _servicio!;

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (!IniciarServicio())
        {
            return;
        }

        bool salir = false;
        while (!salir)
        {
            MostrarMenuPrincipal();
            string opcion = LeerTexto();

            switch (opcion)
            {
                case "1": MenuProductos(); break;
                case "2": MenuProveedores(); break;
                case "3": MenuInventario(); break;
                case "4": MenuHistorial(); break;
                case "5": MenuReportes(); break;
                case "0":
                    salir = true;
                    Console.WriteLine("\nSaliendo del sistema. ¡Hasta pronto!");
                    break;
                default:
                    Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                    Pausa();
                    break;
            }
        }
    }

    // ---------------------------------------------------------------- Inicio

    /// <summary>
    /// Carga la configuración y comprueba la conexión. Si falta la configuración el programa
    /// termina de forma controlada; si solo falla la conexión, el menú sigue disponible.
    /// </summary>
    private static bool IniciarServicio()
    {
        try
        {
            _servicio = new AlmacenService();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nNo se pudo iniciar el sistema: {ex.Message}");
            Pausa();
            return false;
        }

        var (exito, mensaje) = _servicio.ProbarConexion();
        if (exito)
        {
            Console.WriteLine($"\n[OK] {mensaje}");
        }
        else
        {
            Console.WriteLine($"\n[ADVERTENCIA] {mensaje}");
            Console.WriteLine("El menú estará disponible, pero las operaciones con la base de datos fallarán hasta corregirlo.");
        }

        return true;
    }

    // ---------------------------------------------------------------- Menús

    private static void MostrarMenuPrincipal()
    {
        Console.WriteLine();
        Console.WriteLine("=====================================");
        Console.WriteLine("       ERP - SISTEMA DE ALMACÉN");
        Console.WriteLine("=====================================");
        Console.WriteLine("1. Gestión de productos");
        Console.WriteLine("2. Gestión de proveedores");
        Console.WriteLine("3. Control de inventario");
        Console.WriteLine("4. Historial de movimientos");
        Console.WriteLine("5. Reportes");
        Console.WriteLine("0. Salir");
        Console.WriteLine("=====================================");
        Console.Write("Seleccione una opción: ");
    }

    private static void MenuProductos()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- GESTIÓN DE PRODUCTOS ---");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Consultar todos los productos");
            Console.WriteLine("3. Buscar producto por código o ID");
            Console.WriteLine("4. Modificar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            switch (LeerTexto())
            {
                case "1": Ejecutar(RegistrarProducto); break;
                case "2": Ejecutar(ConsultarProductos); break;
                case "3": Ejecutar(BuscarProducto); break;
                case "4": Ejecutar(ModificarProducto); break;
                case "5": Ejecutar(EliminarProducto); break;
                case "0": volver = true; break;
                default: OpcionInvalida(); break;
            }
        }
    }

    private static void MenuProveedores()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- GESTIÓN DE PROVEEDORES ---");
            Console.WriteLine("1. Registrar proveedor");
            Console.WriteLine("2. Consultar todos los proveedores");
            Console.WriteLine("3. Buscar proveedor por ID");
            Console.WriteLine("4. Modificar proveedor");
            Console.WriteLine("5. Eliminar proveedor");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            switch (LeerTexto())
            {
                case "1": Ejecutar(RegistrarProveedor); break;
                case "2": Ejecutar(ConsultarProveedores); break;
                case "3": Ejecutar(BuscarProveedor); break;
                case "4": Ejecutar(ModificarProveedor); break;
                case "5": Ejecutar(EliminarProveedor); break;
                case "0": volver = true; break;
                default: OpcionInvalida(); break;
            }
        }
    }

    private static void MenuInventario()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- CONTROL DE INVENTARIO ---");
            Console.WriteLine("1. Registrar entrada de productos");
            Console.WriteLine("2. Registrar salida de productos");
            Console.WriteLine("3. Consultar existencias actuales");
            Console.WriteLine("4. Agregar solicitud pendiente (cola)");
            Console.WriteLine("5. Procesar la siguiente solicitud");
            Console.WriteLine("6. Ver solicitudes pendientes");
            Console.WriteLine("7. Ver operaciones recientes de la sesión");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            switch (LeerTexto())
            {
                case "1": Ejecutar(RegistrarEntrada); break;
                case "2": Ejecutar(RegistrarSalida); break;
                case "3": Ejecutar(ConsultarExistencias); break;
                case "4": Ejecutar(AgregarSolicitud); break;
                case "5": Ejecutar(ProcesarSiguienteSolicitud); break;
                case "6": Ejecutar(VerSolicitudesPendientes); break;
                case "7": Ejecutar(VerOperacionesRecientes); break;
                case "0": volver = true; break;
                default: OpcionInvalida(); break;
            }
        }
    }

    private static void MenuHistorial()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- HISTORIAL DE MOVIMIENTOS ---");
            Console.WriteLine("1. Consultar todos los movimientos");
            Console.WriteLine("2. Consultar movimientos de un producto");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            switch (LeerTexto())
            {
                case "1": Ejecutar(ConsultarHistorial); break;
                case "2": Ejecutar(ConsultarHistorialDeProducto); break;
                case "0": volver = true; break;
                default: OpcionInvalida(); break;
            }
        }
    }

    private static void MenuReportes()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- REPORTES ---");
            Console.WriteLine("1. Productos con bajo stock");
            Console.WriteLine("2. Productos sin existencias");
            Console.WriteLine("3. Total de productos registrados");
            Console.WriteLine("4. Resumen de entradas y salidas");
            Console.WriteLine("5. Demostración de estructuras de datos (extra)");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");

            switch (LeerTexto())
            {
                case "1": Ejecutar(ReporteBajoStock); break;
                case "2": Ejecutar(ReporteSinExistencias); break;
                case "3": Ejecutar(ReporteTotalProductos); break;
                case "4": Ejecutar(ReporteResumenMovimientos); break;
                case "5": Ejecutar(DemostrarEstructuras); break;
                case "0": volver = true; break;
                default: OpcionInvalida(); break;
            }
        }
    }

    // ------------------------------------------------ Productos (operaciones)

    private static void RegistrarProducto()
    {
        Console.WriteLine("\n--- Registrar producto ---");
        Producto producto = new Producto();

        producto.Codigo = Preguntar("Código: ");
        producto.Nombre = Preguntar("Nombre: ");

        if (!PedirDecimal("Precio: ", out decimal precio)) return;
        producto.Precio = precio;

        if (!PedirEntero("Existencias iniciales (0 si no hay): ", out int existencias)) return;
        producto.Existencias = existencias;

        MostrarProveedoresDisponibles();
        string textoProveedor = Preguntar("ID del proveedor (Enter = sin proveedor): ");
        if (textoProveedor.Length > 0)
        {
            if (!TryParsearEntero(textoProveedor, out int proveedorId))
            {
                MostrarNumeroInvalido();
                return;
            }
            producto.ProveedorId = proveedorId;
        }

        MostrarResultado(Servicio.RegistrarProducto(producto));
    }

    private static void ConsultarProductos()
    {
        List<Producto> productos = Servicio.ObtenerProductos();
        if (productos.Count == 0)
        {
            Console.WriteLine("\nNo hay productos registrados.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"ID",-5}{"Código",-12}{"Nombre",-30}{"Precio",12}{"Exist.",8}  {"Proveedor",-25}");
        Console.WriteLine(new string('-', 94));
        foreach (Producto p in productos)
        {
            Console.WriteLine($"{p.Id,-5}{Recortar(p.Codigo, 11),-12}{Recortar(p.Nombre, 29),-30}" +
                              $"{p.Precio,12:N2}{p.Existencias,8}  {Recortar(p.ProveedorNombre ?? "(sin proveedor)", 25),-25}");
        }
        Console.WriteLine($"\nTotal: {productos.Count} producto(s).");
    }

    private static void BuscarProducto()
    {
        Console.WriteLine("\n--- Buscar producto ---");
        Producto? producto = Servicio.BuscarProducto(Preguntar("Código o ID del producto: "));
        if (producto == null)
        {
            Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
            return;
        }

        MostrarDetalleProducto(producto);
    }

    private static void ModificarProducto()
    {
        Console.WriteLine("\n--- Modificar producto ---");
        Producto? producto = Servicio.BuscarProducto(Preguntar("Código o ID del producto a modificar: "));
        if (producto == null)
        {
            Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
            return;
        }

        MostrarDetalleProducto(producto);
        Console.WriteLine("\nPresione Enter en un campo para conservar su valor actual.");
        Console.WriteLine("(Las existencias solo cambian con entradas y salidas en Control de inventario.)");

        string texto = Preguntar($"Código [{producto.Codigo}]: ");
        if (texto.Length > 0) producto.Codigo = texto;

        texto = Preguntar($"Nombre [{producto.Nombre}]: ");
        if (texto.Length > 0) producto.Nombre = texto;

        texto = Preguntar($"Precio [{producto.Precio:N2}]: ");
        if (texto.Length > 0)
        {
            if (!TryParsearDecimal(texto, out decimal precio))
            {
                MostrarNumeroInvalido();
                return;
            }
            producto.Precio = precio;
        }

        MostrarProveedoresDisponibles();
        string actual = producto.ProveedorId?.ToString() ?? "ninguno";
        texto = Preguntar($"ID del proveedor [{actual}] (0 = sin proveedor): ");
        if (texto.Length > 0)
        {
            if (!TryParsearEntero(texto, out int proveedorId))
            {
                MostrarNumeroInvalido();
                return;
            }
            producto.ProveedorId = proveedorId == 0 ? null : proveedorId;
        }

        MostrarResultado(Servicio.ModificarProducto(producto));
    }

    private static void EliminarProducto()
    {
        Console.WriteLine("\n--- Eliminar producto ---");
        Producto? producto = Servicio.BuscarProducto(Preguntar("Código o ID del producto a eliminar: "));
        if (producto == null)
        {
            Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
            return;
        }

        MostrarDetalleProducto(producto);
        if (!Confirmar("\n¿Está seguro de que desea eliminarlo? (s/n): "))
        {
            Console.WriteLine("\nOperación cancelada.");
            return;
        }

        MostrarResultado(Servicio.EliminarProducto(producto.Id));
    }

    // ---------------------------------------------- Proveedores (operaciones)

    private static void RegistrarProveedor()
    {
        Console.WriteLine("\n--- Registrar proveedor ---");
        Proveedor proveedor = new Proveedor
        {
            Nombre = Preguntar("Nombre: "),
            Telefono = Preguntar("Teléfono: "),
            Correo = Preguntar("Correo electrónico: ")
        };

        MostrarResultado(Servicio.RegistrarProveedor(proveedor));
    }

    private static void ConsultarProveedores()
    {
        List<Proveedor> proveedores = Servicio.ObtenerProveedores();
        if (proveedores.Count == 0)
        {
            Console.WriteLine("\nNo hay proveedores registrados.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"ID",-5}{"Nombre",-30}{"Teléfono",-16}{"Correo",-35}");
        Console.WriteLine(new string('-', 86));
        foreach (Proveedor p in proveedores)
        {
            Console.WriteLine($"{p.Id,-5}{Recortar(p.Nombre, 29),-30}{Recortar(p.Telefono, 15),-16}{Recortar(p.Correo, 34),-35}");
        }
        Console.WriteLine($"\nTotal: {proveedores.Count} proveedor(es).");
    }

    private static void BuscarProveedor()
    {
        Console.WriteLine("\n--- Buscar proveedor ---");
        if (!PedirEntero("ID del proveedor: ", out int id)) return;

        Proveedor? proveedor = Servicio.BuscarProveedor(id);
        if (proveedor == null)
        {
            Console.WriteLine("\nNo se encontró ningún proveedor con ese ID.");
            return;
        }

        MostrarDetalleProveedor(proveedor);
    }

    private static void ModificarProveedor()
    {
        Console.WriteLine("\n--- Modificar proveedor ---");
        if (!PedirEntero("ID del proveedor a modificar: ", out int id)) return;

        Proveedor? proveedor = Servicio.BuscarProveedor(id);
        if (proveedor == null)
        {
            Console.WriteLine("\nNo se encontró ningún proveedor con ese ID.");
            return;
        }

        MostrarDetalleProveedor(proveedor);
        Console.WriteLine("\nPresione Enter en un campo para conservar su valor actual.");

        string texto = Preguntar($"Nombre [{proveedor.Nombre}]: ");
        if (texto.Length > 0) proveedor.Nombre = texto;

        texto = Preguntar($"Teléfono [{proveedor.Telefono}]: ");
        if (texto.Length > 0) proveedor.Telefono = texto;

        texto = Preguntar($"Correo [{proveedor.Correo}]: ");
        if (texto.Length > 0) proveedor.Correo = texto;

        MostrarResultado(Servicio.ModificarProveedor(proveedor));
    }

    private static void EliminarProveedor()
    {
        Console.WriteLine("\n--- Eliminar proveedor ---");
        if (!PedirEntero("ID del proveedor a eliminar: ", out int id)) return;

        Proveedor? proveedor = Servicio.BuscarProveedor(id);
        if (proveedor == null)
        {
            Console.WriteLine("\nNo se encontró ningún proveedor con ese ID.");
            return;
        }

        MostrarDetalleProveedor(proveedor);
        if (!Confirmar("\n¿Está seguro de que desea eliminarlo? (s/n): "))
        {
            Console.WriteLine("\nOperación cancelada.");
            return;
        }

        MostrarResultado(Servicio.EliminarProveedor(proveedor.Id));
    }

    // ----------------------------------------------- Inventario (operaciones)

    private static void RegistrarEntrada()
    {
        Console.WriteLine("\n--- Registrar entrada de productos ---");
        RegistrarMovimiento(esEntrada: true);
    }

    private static void RegistrarSalida()
    {
        Console.WriteLine("\n--- Registrar salida de productos ---");
        RegistrarMovimiento(esEntrada: false);
    }

    private static void RegistrarMovimiento(bool esEntrada)
    {
        Producto? producto = Servicio.BuscarProducto(Preguntar("Código o ID del producto: "));
        if (producto == null)
        {
            Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
            return;
        }

        Console.WriteLine($"\nProducto: {producto.Codigo} - {producto.Nombre}");
        Console.WriteLine($"Existencias actuales: {producto.Existencias}");

        if (!PedirEntero("Cantidad: ", out int cantidad)) return;

        MostrarResultado(esEntrada
            ? Servicio.RegistrarEntrada(producto.Id, cantidad)
            : Servicio.RegistrarSalida(producto.Id, cantidad));
    }

    private static void ConsultarExistencias()
    {
        Console.WriteLine("\n--- Existencias actuales ---");
        string texto = Preguntar("Código o ID del producto (Enter = todos): ");

        List<Producto> productos;
        if (texto.Length == 0)
        {
            productos = Servicio.ObtenerProductos();
        }
        else
        {
            Producto? producto = Servicio.BuscarProducto(texto);
            if (producto == null)
            {
                Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
                return;
            }
            productos = new List<Producto> { producto };
        }

        if (productos.Count == 0)
        {
            Console.WriteLine("\nNo hay productos registrados.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"ID",-5}{"Código",-12}{"Nombre",-30}{"Exist.",8}  {"Estado",-16}");
        Console.WriteLine(new string('-', 71));
        foreach (Producto p in productos)
        {
            Console.WriteLine($"{p.Id,-5}{Recortar(p.Codigo, 11),-12}{Recortar(p.Nombre, 29),-30}" +
                              $"{p.Existencias,8}  {Servicio.EstadoStock(p.Existencias),-16}");
        }
        Console.WriteLine($"\nBajo stock: {Servicio.UmbralBajoStock} unidades o menos.");
    }

    // ------------------------------------------------ Historial (operaciones)

    private static void ConsultarHistorial()
    {
        Console.WriteLine("\n--- Historial de movimientos ---");
        MostrarMovimientos(Servicio.ObtenerMovimientos(), "No hay movimientos registrados.");
    }

    private static void ConsultarHistorialDeProducto()
    {
        Console.WriteLine("\n--- Movimientos de un producto ---");
        Producto? producto = Servicio.BuscarProducto(Preguntar("Código o ID del producto: "));
        if (producto == null)
        {
            Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
            return;
        }

        Console.WriteLine($"\nProducto: {producto.Codigo} - {producto.Nombre} (existencias actuales: {producto.Existencias})");
        MostrarMovimientos(Servicio.ObtenerMovimientosDeProducto(producto.Id), "Este producto no tiene movimientos.");
    }

    private static void MostrarMovimientos(List<Movimiento> movimientos, string mensajeVacio)
    {
        if (movimientos.Count == 0)
        {
            Console.WriteLine($"\n{mensajeVacio}");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"ID",-6}{"Producto",-36}{"Tipo",-9}{"Cantidad",9}  {"Fecha",-16}");
        Console.WriteLine(new string('-', 78));
        foreach (Movimiento m in movimientos)
        {
            string producto = Recortar($"{m.CodigoProducto} - {m.NombreProducto}", 35);
            Console.WriteLine($"{m.Id,-6}{producto,-36}{m.Tipo,-9}{m.Cantidad,9}  {m.Fecha:yyyy-MM-dd HH:mm}");
        }
        Console.WriteLine($"\nTotal: {movimientos.Count} movimiento(s).");
    }

    // ------------------------------------------ Cola y pila (operaciones)

    private static void AgregarSolicitud()
    {
        Console.WriteLine("\n--- Agregar solicitud pendiente (cola) ---");
        Console.WriteLine("Las solicitudes se procesan en orden: la primera en entrar es la primera en salir.");

        string tipo;
        string opcion = Preguntar("Tipo (1 = Entrada, 2 = Salida): ");
        if (opcion == "1")
        {
            tipo = Movimiento.Entrada;
        }
        else if (opcion == "2")
        {
            tipo = Movimiento.Salida;
        }
        else
        {
            Console.WriteLine("\n[Error] Tipo no válido. Escriba 1 o 2.");
            return;
        }

        Producto? producto = Servicio.BuscarProducto(Preguntar("Código o ID del producto: "));
        if (producto == null)
        {
            Console.WriteLine("\nNo se encontró ningún producto con ese código o ID.");
            return;
        }

        if (!PedirEntero("Cantidad: ", out int cantidad)) return;

        MostrarResultado(Servicio.AgregarSolicitud(producto.Id, tipo, cantidad));
    }

    private static void ProcesarSiguienteSolicitud()
    {
        Console.WriteLine("\n--- Procesar la siguiente solicitud ---");
        MostrarResultado(Servicio.ProcesarSiguienteSolicitud());
    }

    private static void VerSolicitudesPendientes()
    {
        Console.WriteLine("\n--- Solicitudes pendientes ---");
        List<Movimiento> pendientes = Servicio.ObtenerSolicitudesPendientes();
        if (pendientes.Count == 0)
        {
            Console.WriteLine("\nNo hay solicitudes pendientes.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"Pos.",-6}{"Tipo",-9}{"Producto",-36}{"Cantidad",9}  {"Solicitada",-10}");
        Console.WriteLine(new string('-', 72));
        int posicion = 1;
        foreach (Movimiento m in pendientes)
        {
            string producto = Recortar($"{m.CodigoProducto} - {m.NombreProducto}", 35);
            Console.WriteLine($"{posicion,-6}{m.Tipo,-9}{producto,-36}{m.Cantidad,9}  {m.Fecha:HH:mm:ss}");
            posicion++;
        }
        Console.WriteLine("\nLa solicitud 1 es la próxima en procesarse.");
        Console.WriteLine("Las solicitudes pendientes viven solo en memoria: se pierden al cerrar el programa.");
    }

    private static void VerOperacionesRecientes()
    {
        Console.WriteLine("\n--- Operaciones recientes de esta sesión ---");
        List<Movimiento> recientes = Servicio.ObtenerOperacionesRecientes();
        if (recientes.Count == 0)
        {
            Console.WriteLine("\nTodavía no se han registrado entradas ni salidas en esta sesión.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"Tipo",-9}{"Producto",-36}{"Cantidad",9}  {"Hora",-8}");
        Console.WriteLine(new string('-', 64));
        foreach (Movimiento m in recientes)
        {
            string producto = Recortar($"{m.CodigoProducto} - {m.NombreProducto}", 35);
            Console.WriteLine($"{m.Tipo,-9}{producto,-36}{m.Cantidad,9}  {m.Fecha:HH:mm:ss}");
        }
        Console.WriteLine("\nLa más reciente aparece primero. Todas quedaron guardadas en el historial de SQL Server.");
    }

    // ------------------------------------------------- Reportes (operaciones)

    private static void ReporteBajoStock()
    {
        Console.WriteLine("\n--- Productos con bajo stock ---");
        Console.WriteLine($"Criterio: de 1 a {Servicio.UmbralBajoStock} unidades (configurable en appsettings.json, Inventario:UmbralBajoStock).");
        MostrarProductosDeReporte(Servicio.ObtenerProductosConBajoStock(), "No hay productos con bajo stock.");
    }

    private static void ReporteSinExistencias()
    {
        Console.WriteLine("\n--- Productos sin existencias ---");
        MostrarProductosDeReporte(Servicio.ObtenerProductosSinExistencias(), "No hay productos sin existencias.");
    }

    private static void ReporteTotalProductos()
    {
        Console.WriteLine("\n--- Total de productos registrados ---");
        Console.WriteLine($"\nTotal de productos registrados: {Servicio.ContarProductos()}");
    }

    private static void ReporteResumenMovimientos()
    {
        Console.WriteLine("\n--- Resumen de entradas y salidas ---");
        var resumen = Servicio.ObtenerResumenMovimientos();

        int totalMovimientos = resumen.NumEntradas + resumen.NumSalidas;
        if (totalMovimientos == 0)
        {
            Console.WriteLine("\nNo hay movimientos registrados.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Entradas: {resumen.NumEntradas,5} movimiento(s)  {resumen.UnidadesEntradas,12:N0} unidad(es)");
        Console.WriteLine($"Salidas:  {resumen.NumSalidas,5} movimiento(s)  {resumen.UnidadesSalidas,12:N0} unidad(es)");
        Console.WriteLine($"Total de movimientos: {totalMovimientos}");
        Console.WriteLine($"Diferencia (entradas - salidas): {resumen.UnidadesEntradas - resumen.UnidadesSalidas:N0} unidad(es)");

        Console.WriteLine("\nDetalle por producto:");
        Console.WriteLine($"{"Código",-12}{"Nombre",-28}{"Entradas",10}{"Salidas",10}{"Saldo",10}{"Exist.",8}");
        Console.WriteLine(new string('-', 78));
        foreach (ResumenProducto fila in resumen.PorProducto)
        {
            Console.WriteLine($"{Recortar(fila.Codigo, 11),-12}{Recortar(fila.Nombre, 27),-28}" +
                              $"{fila.Entradas,10:N0}{fila.Salidas,10:N0}{fila.Saldo,10:N0}{fila.Existencias,8:N0}");
        }

        int diferentes = resumen.PorProducto.Count(f => f.Saldo != f.Existencias);
        if (diferentes > 0)
        {
            Console.WriteLine($"\nAviso: en {diferentes} producto(s) el saldo del historial no coincide con las existencias.");
        }
    }

    private static void MostrarProductosDeReporte(List<Producto> productos, string mensajeVacio)
    {
        if (productos.Count == 0)
        {
            Console.WriteLine($"\n{mensajeVacio}");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"ID",-5}{"Código",-12}{"Nombre",-30}{"Exist.",8}  {"Proveedor",-25}");
        Console.WriteLine(new string('-', 82));
        foreach (Producto p in productos)
        {
            Console.WriteLine($"{p.Id,-5}{Recortar(p.Codigo, 11),-12}{Recortar(p.Nombre, 29),-30}" +
                              $"{p.Existencias,8}  {Recortar(p.ProveedorNombre ?? "(sin proveedor)", 25),-25}");
        }
        Console.WriteLine($"\nTotal: {productos.Count} producto(s).");
    }

    // ---------------------------------------- Demostración de estructuras

    /// <summary>Demostración aislada con datos de ejemplo (no usa la base de datos).</summary>
    private static void DemostrarEstructuras()
    {
        Console.WriteLine("\n=== Demostración de estructuras de datos (datos de ejemplo, sin base de datos) ===");

        // 1. Lista enlazada propia
        Console.WriteLine("\n1) Lista enlazada simple (ListaEnlazada)");
        ListaEnlazada<string> lista = new ListaEnlazada<string>();
        lista.Agregar("B");
        lista.Agregar("C");
        lista.AgregarAlInicio("A");
        Console.WriteLine($"   Agregar B y C al final, y A al inicio: {string.Join(" -> ", lista)}");
        Console.WriteLine($"   Elemento en la posición 1: {lista.Obtener(1)}   |   Cantidad: {lista.Cantidad}");
        lista.Eliminar(x => x == "B");
        Console.WriteLine($"   Después de eliminar B: {string.Join(" -> ", lista)}");

        // 2. Tabla hash propia
        Console.WriteLine("\n2) Tabla hash propia (TablaHash), capacidad inicial 4");
        TablaHash<string> tabla = new TablaHash<string>(4);
        string[] codigos = { "TOR-001", "GUA-001", "CAS-001", "CAJ-001", "CIN-001", "MAR-001" };
        foreach (string codigo in codigos)
        {
            int capacidadAntes = tabla.Capacidad;
            tabla.Agregar(codigo, $"Producto {codigo}");
            string aviso = tabla.Capacidad != capacidadAntes ? "   <- se duplicó la capacidad y se reubicaron las claves" : "";
            Console.WriteLine($"   Agregar {codigo}: cantidad {tabla.Cantidad}, capacidad {tabla.Capacidad}{aviso}");
        }

        Console.WriteLine("   Cubetas (varias claves en una misma cubeta = colisión):");
        foreach (string linea in tabla.DescribirCubetas())
        {
            Console.WriteLine($"      {linea}");
        }
        Console.WriteLine($"   Cubetas usadas: {tabla.CubetasUsadas} de {tabla.Capacidad}   |   Cadena más larga: {tabla.CadenaMasLarga}");

        Console.WriteLine(tabla.TryObtener("CAS-001", out string? encontrado)
            ? $"   Buscar CAS-001: encontrado -> {encontrado}"
            : "   Buscar CAS-001: no existe");
        Console.WriteLine(tabla.TryObtener("XXX-999", out _)
            ? "   Buscar XXX-999: encontrado"
            : "   Buscar XXX-999: no existe");
        tabla.Eliminar("GUA-001");
        Console.WriteLine($"   Después de eliminar GUA-001: cantidad {tabla.Cantidad}, ¿contiene GUA-001?: {(tabla.Contiene("GUA-001") ? "sí" : "no")}");

        // 3. Cola (FIFO)
        Console.WriteLine("\n3) Cola (Queue): el primero en entrar es el primero en salir");
        Queue<string> cola = new Queue<string>();
        cola.Enqueue("Solicitud 1");
        cola.Enqueue("Solicitud 2");
        cola.Enqueue("Solicitud 3");
        Console.WriteLine("   Orden de salida: " + string.Join(", ", DesencolarTodo(cola)));

        // 4. Pila (LIFO)
        Console.WriteLine("\n4) Pila (Stack): el último en entrar es el primero en salir");
        Stack<string> pila = new Stack<string>();
        pila.Push("Operación 1");
        pila.Push("Operación 2");
        pila.Push("Operación 3");
        Console.WriteLine("   Orden de salida: " + string.Join(", ", DesapilarTodo(pila)));
    }

    private static List<string> DesencolarTodo(Queue<string> cola)
    {
        List<string> salida = new List<string>();
        while (cola.Count > 0) salida.Add(cola.Dequeue());
        return salida;
    }

    private static List<string> DesapilarTodo(Stack<string> pila)
    {
        List<string> salida = new List<string>();
        while (pila.Count > 0) salida.Add(pila.Pop());
        return salida;
    }

    // ---------------------------------------------------- Presentación

    private static void MostrarDetalleProducto(Producto p)
    {
        Console.WriteLine();
        Console.WriteLine($"ID:          {p.Id}");
        Console.WriteLine($"Código:      {p.Codigo}");
        Console.WriteLine($"Nombre:      {p.Nombre}");
        Console.WriteLine($"Precio:      {p.Precio:N2}");
        Console.WriteLine($"Existencias: {p.Existencias}");
        Console.WriteLine($"Proveedor:   {(p.ProveedorId == null ? "(sin proveedor)" : $"{p.ProveedorNombre} (ID {p.ProveedorId})")}");
    }

    private static void MostrarDetalleProveedor(Proveedor p)
    {
        Console.WriteLine();
        Console.WriteLine($"ID:       {p.Id}");
        Console.WriteLine($"Nombre:   {p.Nombre}");
        Console.WriteLine($"Teléfono: {p.Telefono}");
        Console.WriteLine($"Correo:   {p.Correo}");
    }

    /// <summary>Lista corta de proveedores para que el usuario elija un ID.</summary>
    private static void MostrarProveedoresDisponibles()
    {
        List<Proveedor> proveedores = Servicio.ObtenerProveedores();
        Console.WriteLine("\nProveedores disponibles:");
        if (proveedores.Count == 0)
        {
            Console.WriteLine("  (no hay proveedores registrados)");
            return;
        }

        foreach (Proveedor p in proveedores)
        {
            Console.WriteLine($"  {p.Id} - {p.Nombre}");
        }
    }

    private static void MostrarResultado((bool Exito, string Mensaje) resultado)
    {
        Console.WriteLine($"\n{(resultado.Exito ? "[OK]" : "[Error]")} {resultado.Mensaje}");
    }

    private static void MostrarNumeroInvalido()
    {
        Console.WriteLine("\n[Error] El valor ingresado no es un número válido. Operación cancelada.");
    }

    private static string Recortar(string texto, int maximo)
    {
        return texto.Length <= maximo ? texto : texto.Substring(0, maximo - 1) + "…";
    }

    // ------------------------------------------------- Lectura y validación

    /// <summary>Lee una línea de la consola; nunca devuelve null. Si se acaba la entrada devuelve "0" para salir.</summary>
    private static string LeerTexto()
    {
        string? linea = Console.ReadLine();
        return linea == null ? "0" : linea.Trim();
    }

    private static string Preguntar(string pregunta)
    {
        Console.Write(pregunta);
        return LeerTexto();
    }

    private static bool Confirmar(string pregunta)
    {
        return Preguntar(pregunta).Equals("s", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Acepta punto o coma como separador decimal.</summary>
    private static bool TryParsearDecimal(string texto, out decimal valor)
    {
        return decimal.TryParse(texto.Replace(',', '.'),
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out valor);
    }

    private static bool TryParsearEntero(string texto, out int valor)
    {
        return int.TryParse(texto, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out valor);
    }

    private static bool PedirDecimal(string pregunta, out decimal valor)
    {
        if (TryParsearDecimal(Preguntar(pregunta), out valor))
            return true;

        MostrarNumeroInvalido();
        return false;
    }

    private static bool PedirEntero(string pregunta, out int valor)
    {
        if (TryParsearEntero(Preguntar(pregunta), out valor))
            return true;

        MostrarNumeroInvalido();
        return false;
    }

    /// <summary>
    /// Ejecuta una operación y muestra cualquier error de base de datos con un mensaje comprensible,
    /// sin cerrar el programa. Al final espera un Enter para que se pueda leer el resultado.
    /// </summary>
    private static void Ejecutar(Action operacion)
    {
        try
        {
            operacion();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[Error] {ConexionBD.DescribirError(ex)}");
        }
        Pausa();
    }

    private static void OpcionInvalida()
    {
        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
    }

    private static void Pausa()
    {
        Console.Write("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    /// <summary>Marcador temporal de las funciones que se implementan en etapas posteriores.</summary>
    private static void Pendiente(string nombre)
    {
        Console.WriteLine($"\n[{nombre}] aún no implementado.");
    }
}
