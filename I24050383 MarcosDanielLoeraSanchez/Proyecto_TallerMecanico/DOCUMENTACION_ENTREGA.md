# AutoFix Pro — Documentación de entrega

**Proyecto:** TallerMecanicoApp  
**Asignatura:** Estructura de Datos  
**Tecnología:** C# · .NET 10 Windows Forms · SQL Server / LocalDB

## 1. Fundamentación

AutoFix Pro registra clientes, vehículos, entradas al taller, diagnósticos, fallas confirmadas, trabajos, refacciones y servicios realizados. Con esos datos calcula el costo total y promedio por orden entregada, identifica los tipos de falla más frecuentes y genera alertas preventivas según kilometraje. La alerta se basa en el intervalo del catálogo y la última lectura disponible. Para una regla con historial, el objetivo es el kilometraje del último servicio más el intervalo. Si falta historial, la aplicación y el reporte indican cuando estiman desde 0 km.

SQL Server administra la persistencia, las relaciones y las escrituras transaccionales. C# materializa colecciones tipadas y ejecuta los algoritmos de reportes, búsqueda global y cola de pedidos. La interfaz de Reportes puede usar SQL Server o `DatosMockService` con el mismo servicio de análisis. El Dashboard usa consultas SQL para mostrar los indicadores operativos.

| Capa | Responsabilidad | Referencia |
|---|---|---|
| Interfaz | Capturar datos, abrir fichas y órdenes, mostrar resultados y exportar el reporte. | [Form1.cs](TallerMecanicoApp/Form1.cs), [FrmDetalleOrden.cs](TallerMecanicoApp/FrmDetalleOrden.cs) y [UC_Reportes.cs](TallerMecanicoApp/UC_Reportes.cs) |
| Dominio | Encapsular la transición de estados, el vínculo de costos con fallas y el cálculo del total. | [OrdenServicio.cs](TallerMecanicoApp/Models/OrdenServicio.cs), métodos `CambiarEstado()` y `CalcularTotal()` |
| Servicios | Indexar, agrupar, ordenar, buscar umbrales y gestionar el FIFO. | [IndiceBusquedaGlobal.cs](TallerMecanicoApp/Services/IndiceBusquedaGlobal.cs), [ServicioReportes.cs](TallerMecanicoApp/Services/Analisis/ServicioReportes.cs), [AnalisisPreventivo.cs](TallerMecanicoApp/Services/Analisis/AnalisisPreventivo.cs) y [ColaPedidosRefacciones.cs](TallerMecanicoApp/Services/ColaPedidosRefacciones.cs) |
| Persistencia | Leer modelos y proteger las operaciones de escritura con parámetros tipados y transacciones. | [DbConfig.cs](TallerMecanicoApp/DbConfig.cs), [OrdenRepository.cs](TallerMecanicoApp/Repositories/OrdenRepository.cs) y [ReportesRepository.cs](TallerMecanicoApp/Repositories/ReportesRepository.cs) |

## 2. Planeación y requisitos de interacción

| Interacción | Acción y resultado esperado |
|---|---|
| Recepción y búsqueda | Presionar **Enter** en el buscador superior con una placa, VIN o teléfono completo. El diálogo muestra las coincidencias y la ficha seleccionada. Desde una ficha de vehículo, **Abrir última orden** abre el detalle de la orden más reciente, si existe. Un teléfono compartido muestra cada cliente asociado. |
| Entrada | Elegir vehículo, capturar el kilometraje y describir la falla reportada. El alta inicia en `Recibido`. Si Órdenes está abierta, el listado se recarga y conserva el filtro activo. Una lectura menor a la última se rechaza. Una lectura igual es válida. |
| Atención y cierre | Avanzar por `Recibido` → `En Diagnóstico` → `En Reparación` → `Listo para Entrega` → `Entregado`. En el detalle se capturan el diagnóstico, las fallas, la mano de obra, las refacciones y los servicios realizados. Para entregar hay que guardar un diagnóstico distinto de `Pendiente de diagnóstico` y con contenido. Una orden entregada queda en solo lectura. |
| Inventario y pedidos | Buscar por SKU, descripción o categoría. Las piezas sin stock aparecen como **0 (Agotado)**. Desde Inventario o desde la orden se puede encolar un pedido. **Simular Recepción de Pedido** recibe la cabecera global, actualiza las existencias y luego la retira de la cola. |
| Preventivo | La entrada muestra avisos con el kilometraje capturado. El reporte usa la última lectura registrada y las reglas que aplican al vehículo. Una alerta entra en el reporte si faltan 500 km o menos para el objetivo, si el kilometraje coincide con él o si ya lo superó. |
| Reportes | Elegir el periodo, el origen y **Actualizar**. El periodo filtra las entregas y su ranking de fallas. Las alertas y la cola son actuales. **Exportar reporte (.TXT)** guarda la vista calculada junto con su origen, periodo, métricas, ranking, alertas y cola. |

El buscador carga los catálogos cuando se usa por primera vez y después consulta la copia en memoria. Las altas locales de clientes y vehículos invalidan esa copia, al igual que cerrar el formulario de nueva entrada, que puede incluir un alta exprés. Los cambios hechos por otra instancia se incorporan al siguiente recargado del índice o al volver a abrir la aplicación. El teléfono conserva todos sus dígitos, incluido el prefijo, e ignora espacios, paréntesis, guiones, puntos y el signo `+`. La cola de pedidos es compartida dentro del proceso y dura lo que dura la sesión. Las existencias ya recibidas se conservan en SQL Server.

## 3. Diseño de TDA y complejidad Big-O

Las complejidades describen el procesamiento en memoria. El tiempo de acceso de un diccionario es promedio. La lectura inicial de SQL Server y las escrituras de inventario tienen su propio costo.

| Estructura o algoritmo | Método y uso | Tiempo y espacio |
|---|---|---|
| `Dictionary<string, Vehiculo>` y `Dictionary<string, List<Cliente>>` | [IndiceBusquedaGlobal.cs](TallerMecanicoApp/Services/IndiceBusquedaGlobal.cs), constructor y `Buscar()`. Una clave distinta por placa o VIN y una lista por teléfono. [Form1.cs](TallerMecanicoApp/Form1.cs), `TxtBuscadorGlobal_KeyDown()`, carga el índice y muestra el resultado. | Construcción esperada **O(v+c)** para `v` vehículos y `c` clientes con campos de longitud acotada, espacio **O(v+c)**. Consulta **O(L)** para normalizar y calcular el hash de una clave de longitud `L`, con un número fijo de accesos **O(1)** promedio. Mostrar `p` coincidencias cuesta **O(p)**. |
| `List<OrdenServicio>` y colecciones de detalle | [ServicioReportes.cs](TallerMecanicoApp/Services/Analisis/ServicioReportes.cs), `Generar()`. Recorre las órdenes, filtra por fecha de entrega inclusiva y suma con [OrdenServicio.cs](TallerMecanicoApp/Models/OrdenServicio.cs), `CalcularTotal()`. Si no hay entregas el promedio queda sin valor. | El filtro y la suma recorren **O(n+d)** para `n` órdenes y `d` líneas de las entregas seleccionadas. La suma por orden usa **O(1)** auxiliar. La generación completa también incluye los índices, los grupos y las colas descritos abajo. |
| Diccionario con clave `(Sistema, TipoFalla)` | [ServicioReportes.cs](TallerMecanicoApp/Services/Analisis/ServicioReportes.cs), `AcumularFallas()` y el ordenamiento en `Generar()`. Agrupa incidencias y suma costos ligados al ID de cada falla. Las líneas generales se incluyen en el total de la orden. | Acumulación esperada **O(d+f)** para `d` líneas y `f` fallas de las órdenes elegidas. Ordena `k` grupos en **O(k log k)**. Usa **O(k+u)** espacio, donde `u` es el máximo de fallas con costos vinculados en una orden. |
| `Dictionary<int, List<ServicioRealizado>>` | [AnalisisPreventivo.cs](TallerMecanicoApp/Services/Analisis/AnalisisPreventivo.cs), `IndexarHistorial()`. Agrupa por ID de vehículo. | **O(h)** esperado de tiempo y **O(h)** espacio para `h` servicios. Acceder a la lista de un vehículo es **O(1)** promedio. |
| Lista ordenada y búsqueda binaria | [AnalisisPreventivo.cs](TallerMecanicoApp/Services/Analisis/AnalisisPreventivo.cs), `GenerarAlertas()` y `BinarySearch()`. Se ordena por kilometraje objetivo y se busca el primer objetivo mayor que `kmActual + 500`. El corte incluye todos los empates. | Para `m` reglas de un vehículo, construir y ordenar los objetivos cuesta **O(m log m)** y usa **O(m)** espacio. Buscar el corte cuesta **O(log m)** y usa **O(1)** auxiliar. Emitir `a` avisos cuesta **O(a)**. La ordenación de las alertas finales se realiza después. |
| `Queue<OrdenServicio>` | [ServicioReportes.cs](TallerMecanicoApp/Services/Analisis/ServicioReportes.cs), `ConstruirCola()`. Ordena por fecha de llegada y usa el folio como desempate. Después construye el FIFO de órdenes en `Recibido`. | Para `r` recibidas, ordenar cuesta **O(r log r)** y recorrer el FIFO **O(r)**. Con el índice de placas para `v` vehículos, se usa **O(r+v)** espacio y se agrega **O(v)** de construcción. |
| `Queue<PedidoRefaccion>` | [ColaPedidosRefacciones.cs](TallerMecanicoApp/Services/ColaPedidosRefacciones.cs), `Encolar()`, `ObtenerPendientes()` y `RecibirSiguiente()`. La cola es privada. Se consulta su cabecera, se guarda la recepción y se desencola tras confirmarse la escritura. | Encolar cuesta **O(1)** amortizado y **O(q)** si crece el arreglo. Consultar o retirar la cabecera cuesta **O(1)** en memoria. El espacio de la cola y la copia de `q` pendientes son **O(q)**. Obtener la copia también cuesta **O(q)** en tiempo. |
| Diccionario de listas de detalle | [ReportesRepository.cs](TallerMecanicoApp/Repositories/ReportesRepository.cs), `Cargar()` y `LeerDetalle<T>()`. Carga fallas, mano de obra y refacciones en conjuntos separados e indexa cada conjunto por ID de orden. | Indexar `s` filas toma **O(s)** esperado y **O(s)** espacio en memoria. |
| Estado de orden encapsulado | [OrdenServicio.cs](TallerMecanicoApp/Models/OrdenServicio.cs), `SiguienteEstado` y `CambiarEstado()`. Valida la siguiente transición y protege el cierre con diagnóstico y fecha. [OrdenRepository.cs](TallerMecanicoApp/Repositories/OrdenRepository.cs), `CambiarEstado()`, aplica la transición con la orden bloqueada. | Consultar el siguiente estado y comprobar la transición son **O(1)** en tiempo y espacio con el diagnóstico de longitud acotada. |

`OrdenRepository.RegistrarEntrada()` ejecuta `ValidarKilometrajeEntrada()` antes de insertar, en la misma transacción. Considera las lecturas de entradas y de mantenimientos realizados. Si coinciden en fecha y hora, usa el kilometraje mayor. El bloqueo del vehículo evita que dos altas simultáneas de la misma unidad validen contra la misma lectura previa.

## 4. Manual de reproducción y pruebas

### Preparar una base de demostración

Usa Windows con un SDK capaz de compilar `net10.0-windows`, el runtime de escritorio de .NET 10, una instancia de SQL Server o LocalDB y `sqlcmd`. Ejecuta los comandos desde la carpeta que contiene `TallerMecanicoApp.slnx`. Usa una base vacía de demostración para las pruebas que cambian órdenes o existencias.

```powershell
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -C -b -d master -Q "IF DB_ID(N'TallerMecanicoDemo') IS NULL CREATE DATABASE [TallerMecanicoDemo];"
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -C -b -f 65001 -d TallerMecanicoDemo -i 'database\schema.sql'
$env:AUTOFIX_DB_CONNECTION = 'Server=(localdb)\MSSQLLocalDB;Database=TallerMecanicoDemo;Trusted_Connection=True;TrustServerCertificate=True;'
dotnet build
dotnet run --project 'TallerMecanicoApp\TallerMecanicoApp.csproj'
```

[schema.sql](database/schema.sql) instala las tablas y agrega datos ficticios. Ejecútalo una sola vez por base vacía. Para una base ya instalada con el esquema previo y sin `Inventario.Categoria`, revisa [001_inventario_categoria.sql](database/migrations/001_inventario_categoria.sql). Al iniciar desde Visual Studio, la variable de entorno debe estar disponible en el proceso que lo lanza. Si no hay variable, la aplicación intenta abrir `TallerMecanicoDB` en LocalDB.

### Casos de prueba

| Tipo | Pasos | Resultado esperado |
|---|---|---|
| Normal | Busca ` demo-001 ` con **Enter**. Revisa su ficha y pulsa **Abrir última orden**. | Coincide con `DEMO-001` y abre el último folio de ese vehículo en el detalle existente. |
| Normal | Da de alta un vehículo con VIN desde **Vehículos**. En la barra superior busca ese VIN en minúsculas. | El índice se recarga tras el alta y muestra su ficha. Si aún no tiene órdenes, el botón informa que no hay una registrada. |
| Límite | Da de alta dos clientes ficticios con el mismo teléfono usando separadores distintos. Busca el número con el mismo prefijo y sin separadores. | Aparecen ambas coincidencias y es posible consultar las dos fichas. |
| Error | Presiona **Enter** con una placa inexistente. Repite con el buscador vacío. | Para la placa inexistente aparece un aviso. La búsqueda vacía no abre un diálogo. |
| Normal | Abre **Órdenes**, deja el filtro vacío, agrega una entrada desde el encabezado y guarda con un kilometraje superior al anterior. | La vista sigue en Órdenes y muestra el nuevo folio. |
| Límite | Registra otra entrada para el mismo vehículo con el último kilometraje exacto. | La entrada se acepta. |
| Error | Intenta registrar un kilometraje menor al último o negativo. Comprueba el listado. | Sale un aviso y no se crea una orden. |
| Error | En una orden nueva avanza hasta `Listo para Entrega`. Intenta entregar conservando `Pendiente de diagnóstico`. Luego guarda el diagnóstico vacío y vuelve a intentar. | Ambos intentos se rechazan. Se mantiene `Listo para Entrega` y la fecha de entrega sigue vacía. |
| Normal y error | Guarda un diagnóstico técnico, registra el detalle de lo realizado y entrega. Vuelve a abrir la orden. | La entrega se guarda con fecha. La orden abre en solo lectura y no permite entregar de nuevo. |
| Normal | Crea dos refacciones ficticias con stock inicial 0. Abre **Pedir refacción**, encola primero una pieza, luego la otra, y simula una recepción. | Se retira la primera petición, su stock aumenta y la segunda sigue pendiente. Prueba el mismo flujo desde una orden al intentar consumir una pieza agotada. |
| Límite | En Reportes selecciona **Usar datos de prueba** y mantén el periodo inicial. Observa la alerta del Toyota en 39 800 km. | El objetivo de enfriamiento es 40 000 km y quedan 200 km. El periodo muestra 2 entregas, total de 1 800.00, promedio de 900.00 y una orden en cola. |
| Normal | Exporta ese reporte como `.txt` y abre el archivo. | Se leen el origen, el periodo, las cuatro secciones de resultados y los caracteres acentuados. |
| Límite y error | Selecciona un periodo sin entregas, pulsa **Actualizar** y después invierte el rango. | Para el periodo vacío se muestra total 0 y `Sin entregas`. Al invertir el rango, se indica el error y se desactiva la exportación. |

Para defender el proyecto en Visual Studio, abre `IndiceBusquedaGlobal.Buscar()`, `ColaPedidosRefacciones.RecibirSiguiente()`, `ServicioReportes.Generar()`, `AnalisisPreventivo.BinarySearch()` y `OrdenServicio.CambiarEstado()`. En cada método puedes identificar el dato de entrada, la operación sobre la estructura, la regla que permanece válida y su costo.
