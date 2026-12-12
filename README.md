# 🛒 Tienda Digital

Aplicación de escritorio para Windows que simula una **tienda en línea de productos digitales** (software, libros, cursos, recursos y tarjetas de regalo). Permite explorar un catálogo, buscar y filtrar productos, armar un carrito de compras y finalizar la compra generando un **recibo con claves de descarga**.

Está desarrollada en **C# con Windows Forms (.NET Framework 4.5)**. Toda la interfaz se dibuja con controles propios (botones, tarjetas, chips, campos de texto y notificaciones), con un estilo **minimalista**: neutros claros, un solo color de acento y tipografía Segoe UI.

> ⚠️ **Proyecto de demostración:** no procesa pagos reales ni guarda datos de tarjeta.

---

## 📸 Capturas de pantalla

### Pantalla principal

<p align="center">
  <img src="https://github.com/user-attachments/assets/b207812e-646d-4121-9ea6-53089229648c" width="800" alt="Pantalla principal de Tienda Digital">
</p>

La ventana principal (1280 × 780 px, redimensionable hasta un mínimo de 1040 × 640) se divide en dos zonas:

| Zona | Qué muestra |
|------|-------------|
| **Izquierda: catálogo** | Nombre de la tienda y su lema, el **buscador** (arriba a la derecha), los **chips de categoría** (*Todo, Cursos, Libros, Recursos, Software, Tarjetas*), el **contador de resultados**, el botón **Ordenar** y la cuadrícula de **tarjetas de producto**. |
| **Derecha: carrito** | Panel fijo de 400 px con el título *Tu carrito*, el número de artículos, la lista de productos agregados, el desglose de **Subtotal / IVA (16%) / Total** y los botones **Pagar ahora** y **Vaciar carrito**. |

Cada **tarjeta de producto** incluye una ilustración con degradado, la categoría, el nombre, una breve descripción, el precio y el botón para agregar al carrito. También muestra el estado del inventario:

- Los productos con **poco stock** (por ejemplo, *Editor de Fotos Pro*, con 4 unidades) lo indican en la tarjeta.
- Los productos **sin stock** (*Curso de Diseño UI*) no se pueden agregar.
- Si un producto ya está en el carrito, la tarjeta refleja la cantidad agregada.

### Carrito de compras

<p align="center">
  <img src="docs/img/carrito.png" width="800" alt="Carrito con productos agregados">
</p>

Al agregar un producto aparece una **notificación flotante** (*toast*) en la parte inferior con el mensaje `✓ Agregado: <producto>`, que desaparece sola a los 2.2 segundos. En el carrito cada fila permite **aumentar (+)** o **disminuir (−)** la cantidad; si llega a cero, la línea se elimina. Los totales se recalculan al instante y el botón **Pagar ahora** permanece desactivado mientras el carrito esté vacío.

Si intentas agregar más unidades de las que hay en existencia, se muestra el aviso `No hay más existencias de <producto>`.

### Finalizar compra

<p align="center">
  <img src="docs/img/checkout.png" width="500" alt="Ventana Finalizar compra">
</p>

Al pulsar **Pagar ahora** se abre el diálogo *Finalizar compra*, que resume el número de artículos y el total (IVA incluido), y solicita:

1. **Nombre completo** (mínimo 3 caracteres).
2. **Correo electrónico** (se valida el formato; ahí se enviarían las claves).
3. **Método de pago**: *Tarjeta*, *PayPal* o *SPEI*.

Si falta algún dato, aparece un mensaje de error en rojo debajo del formulario. Se puede confirmar con **Enter** y cancelar con **Esc**.

### Recibo con claves de descarga

<p align="center">
  <img src="docs/img/recibo.png" width="600" alt="Recibo de compra generado en un archivo de texto">
</p>

Al confirmar el pago, la aplicación descuenta el stock, vacía el carrito y genera un archivo de texto con la fecha, los datos del cliente, el método de pago, **una clave de descarga única de 16 caracteres por cada unidad comprada** y el desglose de Subtotal, IVA y Total. Después ofrece abrirlo de inmediato.

---

## ✨ Características

- 🗂️ **Catálogo de 11 productos** organizado en 5 categorías.
- 🔎 **Búsqueda en tiempo real** por nombre, descripción o categoría (atajo **Ctrl + F**).
- 🏷️ **Filtro por categoría** mediante chips.
- ↕️ **Ordenamiento** (cada clic cambia al siguiente criterio): Destacados, Precio de menor a mayor, Precio de mayor a menor y Nombre A–Z.
- 🛍️ **Carrito** con control de cantidades y validación de existencias.
- 🧾 **Cálculo automático** de Subtotal, IVA (16 %) y Total en pesos mexicanos (formato `es-MX`).
- 💳 **Flujo de pago simulado** con validación de formulario.
- 📄 **Recibo en `.txt`** con claves de descarga generadas aleatoriamente.
- 🎨 **Interfaz propia** con controles dibujados a mano (bordes redondeados, hover, animaciones suaves y doble búfer para evitar parpadeo).

---

## 🧰 Tecnologías

| Tecnología | Uso |
|------------|-----|
| C# | Lenguaje principal |
| Windows Forms | Interfaz gráfica de escritorio |
| .NET Framework 4.5 | Plataforma de ejecución |
| System.Drawing (GDI+) | Dibujo de controles personalizados |

---

## 📁 Estructura del proyecto

```
Tienda-digital/
├── README.md
├── TiendaDigital.zip            # Copia comprimida del proyecto
└── TiendaDigital/
    ├── TiendaDigital.sln        # Solución de Visual Studio
    ├── TiendaDigital.csproj     # Archivo de proyecto
    ├── Program.cs               # Punto de entrada
    │
    ├── Producto.cs              # Modelo: producto (id, nombre, categoría, precio, stock)
    ├── Catalogo.cs              # Lista de productos, búsqueda y categorías
    ├── Carrito.cs               # Lógica del carrito, IVA y totales
    │
    ├── MainForm.cs              # Ventana principal (catálogo + carrito + pago + recibo)
    ├── CheckoutForm.cs          # Diálogo "Finalizar compra"
    │
    ├── ProductCard.cs           # Tarjeta de producto
    ├── CartRow.cs               # Fila del carrito (+ / −)
    ├── Chip.cs                  # Chips de categoría y método de pago
    ├── CampoTexto.cs            # Campo de texto con placeholder y lupa
    ├── FlatButton.cs            # Botón plano (primario, secundario, fantasma)
    ├── Toast.cs                 # Notificación flotante
    ├── BufferedFlow.cs          # FlowLayoutPanel con doble búfer
    └── Theme.cs                 # Paleta de colores, fuentes y utilidades de dibujo
```

### Arquitectura

El proyecto separa la **lógica de negocio** de la **interfaz**:

- **Modelo / lógica:** `Producto`, `Catalogo` y `Carrito` no dependen de Windows Forms.
- **Vista:** `MainForm` y `CheckoutForm` componen la interfaz con los controles personalizados.
- **Tema:** `Theme` centraliza colores, fuentes y formato de moneda para mantener una apariencia consistente.

---

## ▶️ Cómo ejecutarlo

### Requisitos

- Windows 7 o superior.
- [Visual Studio](https://visualstudio.microsoft.com/) (cualquier edición, incluida Community) con la carga de trabajo **Desarrollo de escritorio con .NET**.
- .NET Framework 4.5 o superior.

### Pasos

1. Clona el repositorio:
   ```bash
   git clone https://github.com/<tu-usuario>/Tienda-digital.git
   ```
2. Abre `TiendaDigital/TiendaDigital.sln` con Visual Studio.
3. Pulsa **F5** (o *Depurar → Iniciar depuración*) para compilar y ejecutar.

### Desde la línea de comandos

En un *Developer Command Prompt for Visual Studio*:

```bash
cd TiendaDigital
msbuild TiendaDigital.sln /p:Configuration=Release
bin\Release\TiendaDigital.exe
```

---

## 🧾 Dónde se guardan los recibos

Los recibos se guardan en la carpeta **Documentos** del usuario:

```
Documentos\TiendaDigital\recibo_AAAAMMDD_HHMMSS.txt
```

Ejemplo de contenido:

```
TIENDA DIGITAL - RECIBO DE COMPRA
=================================
Fecha:   11/12/2026 10:30
Cliente: María López
Correo:  maria@ejemplo.com
Pago:    Tarjeta

1 x Antivirus Total 1 año  $449.00
    Clave de descarga: 3F9A1C7B20D4E586

Subtotal: $449.00
IVA 16%:  $71.84
TOTAL:    $520.84
```

---

## 🛍️ Catálogo incluido

| Categoría | Productos |
|-----------|-----------|
| **Software** | Antivirus Total 1 año · Suite de Oficina · Editor de Fotos Pro |
| **Libros** | eBook: Aprende C# · eBook: Bases de Datos |
| **Cursos** | Curso de Programación Web · Curso de Excel Avanzado · Curso de Diseño UI *(agotado)* |
| **Recursos** | Paquete de Iconos · Plantillas de Presentación |
| **Tarjetas** | Tarjeta de Regalo $500 |

Para agregar o modificar productos, edita el constructor de `Catalogo.cs`:

```csharp
_productos.Add(new Producto(12, "Nombre", "Categoría", "Descripción.", 299.00m, 25));
```

---

## 🚀 Ideas para mejorar

- Guardar el catálogo y el inventario en una base de datos (SQLite o SQL Server).
- Persistir el carrito entre sesiones.
- Integrar una pasarela de pago real.
- Enviar las claves por correo electrónico.
- Agregar imágenes reales de producto en lugar de ilustraciones con degradado.
- Migrar a .NET moderno (WPF o .NET MAUI).

---

## 📄 Licencia

Proyecto con fines educativos y de demostración. Agrega aquí la licencia de tu preferencia (por ejemplo, MIT).
