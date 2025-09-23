# Practica-5-Parcial-DESARROLLO-ARQUITECTURA-SOFTWARE-
# 🏪 Sistema de Gestión de Almacén

Este proyecto consiste en desarrollar una aplicación en **C# Windows Forms** conectada a **SQL Server**, para gestionar productos en un almacén.  
Se debe implementar arquitectura en capas (DAL, BLL, UI) y usar **DataSet** y **DataGridView**.

---

## 📋 Requisitos

### 1. Base de Datos (SQL Server)
Crear la tabla `ALMACEN` con los siguientes campos:

| Campo           | Tipo de dato      | Descripción                               |
|-----------------|-------------------|-------------------------------------------|
| CODIGO          | `VARCHAR(50)` PK  | Identificador único del producto           |
| NOMBRE          | `VARCHAR(100)`    | Nombre del producto                        |
| FECHA_INGRESO   | `DATE`            | Fecha en que ingresó al almacén            |
| FECHA_SALIDA    | `DATE NULL`       | Fecha en que salió (si sigue en stock → `2999-01-01`) |
| CANTIDAD        | `INT`             | Cantidad de unidades en stock              |
| PRECIO_UNITARIO | `DECIMAL(18,2)`   | Precio por unidad                          |

---

### 2. Cálculos en memoria (no en la BD)
- **VALOR_TOTAL** → `CANTIDAD * PRECIO_UNITARIO`.  
- **DIAS_EN_ALMACEN** → Diferencia entre `FECHA_INGRESO` y `FECHA_SALIDA`, o entre `FECHA_INGRESO` y la fecha actual si no salió.  

---

### 3. Funcionalidades de la aplicación
- Cargar datos del almacén en un **DataSet** y mostrarlos en un `DataGridView`.  
- Al agregar un nuevo producto:
  - Validar que `CODIGO` sea único.  
  - Si el producto está en stock → `FECHA_SALIDA = 2999-01-01`.  
  - Calcular automáticamente `VALOR_TOTAL` y `DIAS_EN_ALMACEN`.  
- Permitir **filtrar productos**:
  - Por `VALOR_TOTAL` mayor o dentro de un rango.  
  - Por `NOMBRE` con búsqueda parcial (`LIKE`).  
- Permitir **ordenar productos**:
  - Ascendente/descendente por `FECHA_INGRESO`.  
  - Ascendente/descendente por `VALOR_TOTAL`.  

---

### 4. Procedimientos almacenados
- `SP_INSERT_PRODUCTO` → Inserta un producto si no existe, o actualiza si ya existe (UPSERT).  
- `SP_UPDATE_PRODUCTO` → Actualiza un producto por `CODIGO`.  
- `SP_DELETE_PRODUCTO` → Elimina un producto por `CODIGO`.  
- `SP_OBTENER_PRODUCTOS` → Devuelve todos los productos del almacén.  

---

### 5. Ejemplo de prueba

Insertar productos:

| CODIGO | NOMBRE   | FECHA_INGRESO | FECHA_SALIDA | CANTIDAD | PRECIO_UNITARIO |
|--------|----------|---------------|--------------|----------|-----------------|
| P-001  | Teclado  | 2023-05-10    | 2999-01-01   | 10       | 25.50           |
| P-002  | Monitor  | 2024-01-20    | 2024-06-01   | 5        | 150.00          |
| P-003  | Mouse    | 2025-03-01    | 2999-01-01   | 20       | 10.00           |

La grilla debe mostrar además:

- **VALOR_TOTAL** (ej: Teclado → `255.00`).  
- **DIAS_EN_ALMACEN** calculados.  

---

## 🚀 Extras (opcional)
- Mostrar productos filtrados en una segunda grilla (reporte).  
- Exportar datos filtrados a **Excel o CSV**.  

---

