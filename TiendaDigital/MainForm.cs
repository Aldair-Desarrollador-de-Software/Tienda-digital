using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TiendaDigital
{
    public class MainForm : Form
    {
        private readonly Catalogo _catalogo = new Catalogo();
        private readonly Carrito _carrito = new Carrito();
        private readonly Dictionary<int, ProductCard> _tarjetas = new Dictionary<int, ProductCard>();
        private readonly List<Chip> _chips = new List<Chip>();
        private readonly string[] _ordenes = { "Destacados", "Precio: menor a mayor", "Precio: mayor a menor", "Nombre A–Z" };

        private string _categoria;
        private int _orden;

        private Panel pnlPrincipal;
        private Panel pnlCabecera;
        private Panel pnlCarrito;
        private BufferedFlow flowProductos;
        private BufferedFlow flowCarrito;
        private FlowLayoutPanel flowChips;
        private CampoTexto _busqueda;
        private FlatButton btnOrden;
        private FlatButton btnPagar;
        private FlatButton btnVaciar;
        private Label lblResultados;
        private Label lblSinResultados;
        private Label lblCartConteo;
        private Label lblVacio;
        private Label lblSubtotal;
        private Label lblIva;
        private Label lblTotal;
        private Toast _toast;

        public MainForm()
        {
            Text = "Tienda Digital";
            Font = Theme.Fuente(9f, FontStyle.Regular);
            BackColor = Theme.Bg;
            ClientSize = new Size(1280, 780);
            MinimumSize = new Size(1040, 640);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;

            ConstruirInterfaz();

            foreach (Producto p in _catalogo.Todos())
            {
                Producto prod = p;
                var tarjeta = new ProductCard(prod);
                tarjeta.AgregarClick += delegate { AgregarAlCarrito(prod); };
                tarjeta.MouseEnter += delegate { if (!_busqueda.ContainsFocus) flowProductos.Focus(); };
                _tarjetas[prod.Id] = tarjeta;
            }

            AplicarFiltros();
            RefrescarCarrito();
        }

        // ================================================================ UI

        private void ConstruirInterfaz()
        {
            SuspendLayout();

            // ---------------------------------------------- zona principal
            pnlPrincipal = new Panel();
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Theme.Bg;

            flowProductos = new BufferedFlow();
            flowProductos.Dock = DockStyle.Fill;
            flowProductos.AutoScroll = true;
            flowProductos.WrapContents = true;
            flowProductos.FlowDirection = FlowDirection.LeftToRight;
            flowProductos.Padding = new Padding(32, 4, 12, 24);
            flowProductos.BackColor = Theme.Bg;

            lblSinResultados = new Label();
            lblSinResultados.Text = "No encontramos productos con ese filtro.\nPrueba con otra búsqueda o categoría.";
            lblSinResultados.Font = Theme.Fuente(10.5f, FontStyle.Regular);
            lblSinResultados.ForeColor = Theme.Muted;
            lblSinResultados.Size = new Size(480, 70);
            lblSinResultados.Margin = new Padding(4, 30, 0, 0);

            // cabecera
            pnlCabecera = new Panel();
            pnlCabecera.Dock = DockStyle.Top;
            pnlCabecera.Height = 150;
            pnlCabecera.BackColor = Theme.Bg;

            var lblMarca = new Label();
            lblMarca.Text = "Tienda Digital";
            lblMarca.Font = Theme.Fuente(22f, FontStyle.Bold);
            lblMarca.ForeColor = Theme.Ink;
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(30, 16);

            var lblLema = new Label();
            lblLema.Text = "Software, libros y cursos para descargar al instante.";
            lblLema.Font = Theme.Fuente(10f, FontStyle.Regular);
            lblLema.ForeColor = Theme.Muted;
            lblLema.AutoSize = true;
            lblLema.Location = new Point(34, 62);

            _busqueda = new CampoTexto();
            _busqueda.Placeholder = "Buscar productos…   (Ctrl+F)";
            _busqueda.ConLupa = true;
            _busqueda.Size = new Size(340, 44);
            _busqueda.TextoCambiado += delegate { AplicarFiltros(); };

            flowChips = new FlowLayoutPanel();
            flowChips.AutoSize = true;
            flowChips.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowChips.WrapContents = false;
            flowChips.BackColor = Theme.Bg;
            flowChips.Location = new Point(32, 100);

            var todo = new Chip("Todo");
            todo.Seleccionado = true;
            AgregarChip(todo);
            foreach (string cat in _catalogo.Categorias())
                AgregarChip(new Chip(cat));

            btnOrden = new FlatButton();
            btnOrden.Estilo = EstiloBoton.Secundario;
            btnOrden.Text = "Ordenar: " + _ordenes[0];
            btnOrden.Size = new Size(230, 36);
            btnOrden.BackColor = Theme.Bg;
            btnOrden.Font = Theme.Fuente(9f, FontStyle.Regular);
            btnOrden.Click += delegate
            {
                _orden = (_orden + 1) % _ordenes.Length;
                btnOrden.Text = "Ordenar: " + _ordenes[_orden];
                AplicarFiltros();
            };

            lblResultados = new Label();
            lblResultados.Size = new Size(130, 20);
            lblResultados.TextAlign = ContentAlignment.MiddleRight;
            lblResultados.ForeColor = Theme.Muted;
            lblResultados.Font = Theme.Fuente(9f, FontStyle.Regular);

            pnlCabecera.Controls.AddRange(new Control[] {
                lblMarca, lblLema, _busqueda, flowChips, lblResultados, btnOrden });
            pnlCabecera.Resize += delegate { PosicionarCabecera(); };

            pnlPrincipal.Controls.Add(flowProductos);
            pnlPrincipal.Controls.Add(pnlCabecera);

            // ------------------------------------------------------ carrito
            pnlCarrito = new Panel();
            pnlCarrito.Dock = DockStyle.Right;
            pnlCarrito.Width = 400;
            pnlCarrito.BackColor = Theme.Surface;
            pnlCarrito.Paint += delegate(object s, PaintEventArgs e)
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, 0, pnlCarrito.Height);
            };

            var pnlCartHead = new Panel();
            pnlCartHead.Dock = DockStyle.Top;
            pnlCartHead.Height = 76;
            pnlCartHead.BackColor = Theme.Surface;

            lblCartConteo = new Label();
            lblCartConteo.Dock = DockStyle.Fill;
            lblCartConteo.TextAlign = ContentAlignment.MiddleRight;
            lblCartConteo.ForeColor = Theme.Muted;
            lblCartConteo.Font = Theme.Fuente(9.5f, FontStyle.Regular);
            lblCartConteo.Padding = new Padding(0, 0, 24, 0);

            var lblCartTitulo = new Label();
            lblCartTitulo.Dock = DockStyle.Left;
            lblCartTitulo.Width = 220;
            lblCartTitulo.Text = "Tu carrito";
            lblCartTitulo.Font = Theme.Fuente(16f, FontStyle.Bold);
            lblCartTitulo.ForeColor = Theme.Ink;
            lblCartTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblCartTitulo.Padding = new Padding(24, 0, 0, 0);

            pnlCartHead.Controls.Add(lblCartConteo);
            pnlCartHead.Controls.Add(lblCartTitulo);

            flowCarrito = new BufferedFlow();
            flowCarrito.Dock = DockStyle.Fill;
            flowCarrito.FlowDirection = FlowDirection.TopDown;
            flowCarrito.WrapContents = false;
            flowCarrito.AutoScroll = true;
            flowCarrito.BackColor = Theme.Surface;
            flowCarrito.ClientSizeChanged += delegate { AjustarFilas(); };

            lblVacio = new Label();
            lblVacio.Dock = DockStyle.Fill;
            lblVacio.Text = "Tu carrito está vacío\nElige un producto del catálogo para empezar.";
            lblVacio.TextAlign = ContentAlignment.MiddleCenter;
            lblVacio.ForeColor = Theme.Muted;
            lblVacio.Font = Theme.Fuente(10f, FontStyle.Regular);
            lblVacio.BackColor = Theme.Surface;

            // pie: totales + botones
            var pnlPie = new Panel();
            pnlPie.Dock = DockStyle.Bottom;
            pnlPie.Height = 236;
            pnlPie.BackColor = Theme.Surface;
            pnlPie.Paint += delegate(object s, PaintEventArgs e)
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 24, 0, pnlPie.Width - 24, 0);
            };

            lblSubtotal = new Label();
            lblIva = new Label();
            lblTotal = new Label();

            var tbl = new TableLayoutPanel();
            tbl.Dock = DockStyle.Fill;
            tbl.ColumnCount = 2;
            tbl.RowCount = 3;
            tbl.Padding = new Padding(24, 14, 24, 0);
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            AgregarFila(tbl, 0, "Subtotal", lblSubtotal, false);
            AgregarFila(tbl, 1, "IVA (16%)", lblIva, false);
            AgregarFila(tbl, 2, "Total", lblTotal, true);

            btnPagar = new FlatButton();
            btnPagar.Text = "Pagar ahora";
            btnPagar.Dock = DockStyle.Fill;
            btnPagar.Font = Theme.Fuente(11f, FontStyle.Bold);
            btnPagar.Radio = 12;
            btnPagar.Click += delegate { Pagar(); };

            var pnlPagar = new Panel();
            pnlPagar.Dock = DockStyle.Bottom;
            pnlPagar.Height = 66;
            pnlPagar.Padding = new Padding(24, 8, 24, 10);
            pnlPagar.Controls.Add(btnPagar);

            btnVaciar = new FlatButton();
            btnVaciar.Text = "Vaciar carrito";
            btnVaciar.Estilo = EstiloBoton.Fantasma;
            btnVaciar.Dock = DockStyle.Fill;
            btnVaciar.Font = Theme.Fuente(9f, FontStyle.Regular);
            btnVaciar.Click += delegate { VaciarCarrito(); };

            var pnlVaciar = new Panel();
            pnlVaciar.Dock = DockStyle.Bottom;
            pnlVaciar.Height = 44;
            pnlVaciar.Padding = new Padding(24, 0, 24, 8);
            pnlVaciar.Controls.Add(btnVaciar);

            pnlPie.Controls.Add(tbl);
            pnlPie.Controls.Add(pnlPagar);
            pnlPie.Controls.Add(pnlVaciar);

            pnlCarrito.Controls.Add(flowCarrito);
            pnlCarrito.Controls.Add(lblVacio);
            pnlCarrito.Controls.Add(pnlPie);
            pnlCarrito.Controls.Add(pnlCartHead);

            // ------------------------------------------------- formulario
            Controls.Add(pnlPrincipal);
            Controls.Add(pnlCarrito);

            _toast = new Toast();
            Controls.Add(_toast);
            _toast.BringToFront();

            ResumeLayout(true);
            PosicionarCabecera();
        }

        private void AgregarChip(Chip chip)
        {
            chip.Click += delegate
            {
                foreach (Chip c in _chips) c.Seleccionado = (c == chip);
                _categoria = chip.Text == "Todo" ? null : chip.Text;
                AplicarFiltros();
            };
            _chips.Add(chip);
            flowChips.Controls.Add(chip);
        }

        private void AgregarFila(TableLayoutPanel tbl, int fila, string texto, Label valor, bool destacada)
        {
            var etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Dock = DockStyle.Fill;
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;
            etiqueta.ForeColor = destacada ? Theme.Ink : Theme.Muted;
            etiqueta.Font = Theme.Fuente(destacada ? 11f : 9.5f, destacada ? FontStyle.Bold : FontStyle.Regular);

            valor.Dock = DockStyle.Fill;
            valor.TextAlign = ContentAlignment.MiddleRight;
            valor.ForeColor = Theme.Ink;
            valor.Font = Theme.Fuente(destacada ? 16f : 9.5f, destacada ? FontStyle.Bold : FontStyle.Regular);

            tbl.Controls.Add(etiqueta, 0, fila);
            tbl.Controls.Add(valor, 1, fila);
        }

        private void PosicionarCabecera()
        {
            if (pnlCabecera == null) return;
            _busqueda.Location = new Point(pnlCabecera.Width - _busqueda.Width - 32, 20);
            btnOrden.Location = new Point(pnlCabecera.Width - btnOrden.Width - 32, 100);
            lblResultados.Location = new Point(btnOrden.Left - lblResultados.Width - 12, 108);
        }

        private void AjustarFilas()
        {
            int ancho = flowCarrito.ClientSize.Width;
            foreach (Control c in flowCarrito.Controls)
                if (c.Width != ancho) c.Width = ancho;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F))
            {
                _busqueda.EnfocarCampo();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ============================================================ Catalogo

        private void AplicarFiltros()
        {
            IList<Producto> lista = _catalogo.Buscar(_busqueda.Texto, _categoria);
            IEnumerable<Producto> ordenada = lista;
            switch (_orden)
            {
                case 1: ordenada = lista.OrderBy(p => p.Precio); break;
                case 2: ordenada = lista.OrderByDescending(p => p.Precio); break;
                case 3: ordenada = lista.OrderBy(p => p.Nombre); break;
            }

            flowProductos.SuspendLayout();
            flowProductos.Controls.Clear();
            int n = 0;
            foreach (Producto p in ordenada)
            {
                flowProductos.Controls.Add(_tarjetas[p.Id]);
                n++;
            }
            if (n == 0)
                flowProductos.Controls.Add(lblSinResultados);
            flowProductos.ResumeLayout(true);
            flowProductos.AutoScrollPosition = new Point(0, 0);

            lblResultados.Text = n + (n == 1 ? " producto" : " productos");
        }

        // ============================================================= Carrito

        private void AgregarAlCarrito(Producto p)
        {
            if (_carrito.Agregar(p))
            {
                RefrescarCarrito();
                Aviso("Agregado: " + p.Nombre);
            }
            else
            {
                Aviso("No hay más existencias de " + p.Nombre);
            }
        }

        private void Aviso(string texto)
        {
            _toast.Mostrar(texto, pnlPrincipal.Width);
        }

        private void RefrescarCarrito()
        {
            var viejos = new List<Control>(flowCarrito.Controls.Cast<Control>());

            flowCarrito.SuspendLayout();
            flowCarrito.Controls.Clear();
            foreach (Control c in viejos) c.Dispose();

            foreach (LineaCarrito linea in _carrito.Lineas)
            {
                LineaCarrito l = linea;
                var fila = new CartRow(l);
                fila.Width = flowCarrito.ClientSize.Width;
                fila.MouseEnter += delegate { flowCarrito.Focus(); };
                fila.Mas += delegate
                {
                    if (!_carrito.Agregar(l.Producto))
                        Aviso("No hay más existencias de " + l.Producto.Nombre);
                    BeginInvoke(new Action(RefrescarCarrito));
                };
                fila.Menos += delegate
                {
                    _carrito.Quitar(l.Producto);
                    BeginInvoke(new Action(RefrescarCarrito));
                };
                flowCarrito.Controls.Add(fila);
            }
            flowCarrito.ResumeLayout(true);
            AjustarFilas();

            bool vacio = _carrito.EstaVacio;
            flowCarrito.Visible = !vacio;
            lblVacio.Visible = vacio;
            btnPagar.Enabled = !vacio;
            btnVaciar.Visible = !vacio;

            int articulos = _carrito.Lineas.Sum(x => x.Cantidad);
            lblCartConteo.Text = articulos == 0 ? "" : articulos + (articulos == 1 ? " artículo" : " artículos");
            lblSubtotal.Text = Theme.Moneda(_carrito.Subtotal);
            lblIva.Text = Theme.Moneda(_carrito.Iva);
            lblTotal.Text = Theme.Moneda(_carrito.Total);

            foreach (ProductCard t in _tarjetas.Values)
            {
                LineaCarrito lc = _carrito.Lineas.FirstOrDefault(x => x.Producto.Id == t.Producto.Id);
                t.EnCarrito = lc == null ? 0 : lc.Cantidad;
            }
        }

        private void VaciarCarrito()
        {
            if (_carrito.EstaVacio) return;
            if (MessageBox.Show(this, "¿Quieres quitar todos los productos del carrito?", "Vaciar carrito",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _carrito.Vaciar();
                RefrescarCarrito();
            }
        }

        // ================================================================ Pago

        private void Pagar()
        {
            if (_carrito.EstaVacio) return;

            using (var checkout = new CheckoutForm(_carrito))
            {
                if (checkout.ShowDialog(this) != DialogResult.OK) return;

                string ruta;
                try
                {
                    ruta = GuardarRecibo(checkout.Cliente, checkout.Correo, checkout.MetodoPago);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo guardar el recibo:\n" + ex.Message, Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                foreach (LineaCarrito l in _carrito.Lineas)
                    l.Producto.Stock -= l.Cantidad;

                _carrito.Vaciar();
                foreach (ProductCard t in _tarjetas.Values) t.Refrescar();
                RefrescarCarrito();

                DialogResult abrir = MessageBox.Show(this,
                    "¡Gracias por tu compra!\n\nTu recibo con las claves de descarga se guardó en:\n" + ruta +
                    "\n\n¿Quieres abrirlo ahora?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (abrir == DialogResult.Yes)
                {
                    try { Process.Start(ruta); }
                    catch (Exception) { /* sin programa asociado: se ignora */ }
                }
            }
        }

        private string GuardarRecibo(string cliente, string correo, string metodo)
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TiendaDigital");
            Directory.CreateDirectory(carpeta);

            DateTime ahora = DateTime.Now;
            string archivo = Path.Combine(carpeta, "recibo_" + ahora.ToString("yyyyMMdd_HHmmss") + ".txt");

            var sb = new StringBuilder();
            sb.AppendLine("TIENDA DIGITAL - RECIBO DE COMPRA");
            sb.AppendLine("=================================");
            sb.AppendLine("Fecha:   " + ahora.ToString("dd/MM/yyyy HH:mm", Theme.Mx));
            sb.AppendLine("Cliente: " + cliente);
            sb.AppendLine("Correo:  " + correo);
            sb.AppendLine("Pago:    " + metodo);
            sb.AppendLine();

            foreach (LineaCarrito l in _carrito.Lineas)
            {
                sb.AppendLine(l.Cantidad + " x " + l.Producto.Nombre + "  " + Theme.Moneda(l.Subtotal));
                for (int i = 0; i < l.Cantidad; i++)
                {
                    string clave = Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();
                    sb.AppendLine("    Clave de descarga: " + clave);
                }
            }

            sb.AppendLine();
            sb.AppendLine("Subtotal: " + Theme.Moneda(_carrito.Subtotal));
            sb.AppendLine("IVA 16%:  " + Theme.Moneda(_carrito.Iva));
            sb.AppendLine("TOTAL:    " + Theme.Moneda(_carrito.Total));

            File.WriteAllText(archivo, sb.ToString(), Encoding.UTF8);
            return archivo;
        }
    }
}
