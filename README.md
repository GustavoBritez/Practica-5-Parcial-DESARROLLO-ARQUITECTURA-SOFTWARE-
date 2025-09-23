# Practica-5-Parcial-DESARROLLO-ARQUITECTURA-SOFTWARE-

Sistema de Gestión de Almacén

Una empresa desea informatizar el control de productos en su almacén. Para ello se pide desarrollar una aplicación en C# Windows Forms con conexión a SQL Server, utilizando la arquitectura en capas (DAL, BLL, UI).

Requisitos:

Base de Datos (SQL Server):

Crear la tabla ALMACEN con los siguientes campos:

CODIGO (VARCHAR(50), PK) → Identificador único del producto.

NOMBRE (VARCHAR(100)) → Nombre del producto.

FECHA_INGRESO (DATE) → Fecha en la que ingresó al almacén.

FECHA_SALIDA (DATE, NULL) → Fecha en la que salió del almacén (si sigue en stock, poner fecha por defecto 2999-01-01).

CANTIDAD (INT) → Cantidad de unidades en stock.

PRECIO_UNITARIO (DECIMAL(18,2)) → Precio por unidad.

Cálculos en memoria (no en la BD):

VALOR_TOTAL → Se calcula como CANTIDAD * PRECIO_UNITARIO.

DIAS_EN_ALMACEN → Diferencia entre FECHA_INGRESO y FECHA_SALIDA, o entre FECHA_INGRESO y la fecha actual si no salió del almacén.

Funcionalidades en la aplicación:

Cargar los datos del almacén en un DataSet y mostrarlos en un DataGridView.

Al agregar un nuevo producto:

Validar que CODIGO sea único.

Si el producto aún está en stock, asignar FECHA_SALIDA = 2999-01-01.

Calcular automáticamente los campos adicionales (VALOR_TOTAL, DIAS_EN_ALMACEN).

Permitir filtrar productos:

Por VALOR_TOTAL mayor o dentro de un rango.

Por NOMBRE con búsqueda parcial (LIKE).

Permitir ordenar productos:

Ascendente o descendente por FECHA_INGRESO.

Ascendente o descendente por VALOR_TOTAL.

Procedimientos almacenados:

SP_INSERT_PRODUCTO → Inserta un nuevo producto si no existe, o actualiza si ya existe (UPSERT).

SP_UPDATE_PRODUCTO → Actualiza un producto por su CODIGO.

SP_DELETE_PRODUCTO → Elimina un producto por su CODIGO.

SP_OBTENER_PRODUCTOS → Devuelve todos los productos del almacén.

Extras (opcional):

Mostrar en una segunda grilla los productos filtrados (como un reporte).

Exportar los datos filtrados a un archivo Excel o CSV.
