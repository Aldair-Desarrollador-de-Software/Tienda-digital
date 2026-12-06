using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TiendaDigital
{
    /// <summary>Tarjeta de producto con ilustración, animación al pasar el ratón y botón "Agregar".</summary>
    public class ProductCard : Control
    {
        private const int Radio = 16;

        private readonly Timer _timer = new Timer();
        private float _hover;
        private bool _hoverObjetivo;
        private bool _botonHover;
        private bool _botonDown;
        private int _enCarrito;

        public Producto Producto { get; private set; }
        public event EventHandler AgregarClick;

        public ProductCard(Producto producto)
        {
            Producto = producto;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(240, 300);
            Margin = new Padding(0, 0, 12, 12);
            BackColor = Theme.Bg;

            _timer.Interval = 16;
            _timer.Tick += Animar;
        }

        public int EnCarrito
        {
            get { return _enCarrito; }
            set
            {
                if (_enCarrito != value)
                {
                    _enCarrito = value;
                    Invalidate();
                }
            }
        }

        public void Refrescar()
        {
            Invalidate();
        }

        // ------------------------------------------------------------ geometria

        private RectangleF Cuerpo()
        {
            return new RectangleF(7, 8 - 3f * _hover, Width - 14, Height - 24);
        }

        private Rectangle BotonRect()
        {
            RectangleF c = Cuerpo();
            return new Rectangle((int)(c.Right - 14 - 104), (int)(c.Bottom - 14 - 36), 104, 36);
        }

        // ----------------------------------------------------------- animacion

        private void Animar(object sender, EventArgs e)
        {
            float objetivo = _hoverObjetivo ? 1f : 0f;
            _hover += (objetivo - _hover) * 0.35f;
            if (Math.Abs(objetivo - _hover) < 0.02f)
            {
                _hover = objetivo;
                _timer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hoverObjetivo = true;
            _timer.Start();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverObjetivo = false;
            _botonHover = false;
            _botonDown = false;
            Cursor = Cursors.Default;
            _timer.Start();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool sobre = BotonRect().Contains(e.Location);
            if (sobre != _botonHover)
            {
                _botonHover = sobre;
                Cursor = (sobre && Producto.Stock > 0) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _botonHover && Producto.Stock > 0)
            {
                _botonDown = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_botonDown)
            {
                _botonDown = false;
                Invalidate();
                if (BotonRect().Contains(e.Location) && Producto.Stock > 0 && AgregarClick != null)
                    AgregarClick(this, EventArgs.Empty);
            }
            base.OnMouseUp(e);
        }

        // -------------------------------------------------------------- dibujo

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Suavizar(g);
            g.Clear(BackColor);

            RectangleF cuerpo = Cuerpo();
            bool agotado = Producto.Stock <= 0;

            // Sombra suave que crece con el hover
            float baseA = 1.5f + 2.5f * _hover;
            for (int i = 6; i >= 1; i--)
            {
                RectangleF s = cuerpo;
                s.Inflate(i, i);
                s.Offset(0, 3 + i * 0.6f);
                using (GraphicsPath sp = Theme.Redondo(s, Radio + i))
                using (var sb = new SolidBrush(Color.FromArgb((int)(baseA * (7 - i) / 2f), Theme.Ink)))
                    g.FillPath(sb, sp);
            }

            // Cuerpo blanco + borde
            using (GraphicsPath gp = Theme.Redondo(cuerpo, Radio))
            using (var fill = new SolidBrush(Theme.Surface))
            using (var pen = new Pen(Theme.Mezclar(Theme.Border, Color.FromArgb(199, 210, 254), _hover)))
            {
                g.FillPath(fill, gp);
                g.DrawPath(pen, gp);
            }

            // Ilustracion
            var arte = new RectangleF(cuerpo.X + 10, cuerpo.Y + 10, cuerpo.Width - 20, 112);
            Color c1, c2;
            Theme.Tonos(Producto.Categoria, out c1, out c2);
            using (GraphicsPath ap = Theme.Redondo(arte, 11))
            using (var lg = new LinearGradientBrush(arte, c1, c2, 45f))
                g.FillPath(lg, ap);
            Theme.DibujarIcono(g, Producto.Categoria, arte, Color.FromArgb(185, Theme.Ink));

            if (agotado)
            {
                using (GraphicsPath ap = Theme.Redondo(arte, 11))
                using (var vb = new SolidBrush(Color.FromArgb(165, Color.White)))
                    g.FillPath(vb, ap);
                DibujarPildora(g, "Agotado", arte.X + arte.Width / 2f, arte.Y + arte.Height / 2f, true);
            }
            else if (_enCarrito > 0)
            {
                DibujarPildora(g, "En carrito · " + _enCarrito, arte.X + 8, arte.Y + 8, false);
            }

            // Textos
            float x = cuerpo.X + 14;
            float ancho = cuerpo.Width - 28;
            float y = arte.Bottom + 12;

            using (var sf = new StringFormat(StringFormatFlags.NoWrap))
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;

                // categoria (izquierda) y aviso de stock (derecha)
                sf.Alignment = StringAlignment.Near;
                g.DrawString(Producto.Categoria.ToUpperInvariant(), Theme.Fuente(7.5f, FontStyle.Bold),
                    Brushes.Gray, new RectangleF(x, y, ancho, 16), sf);

                if (!agotado && Producto.Stock <= 5)
                {
                    sf.Alignment = StringAlignment.Far;
                    using (var db = new SolidBrush(Theme.Danger))
                        g.DrawString("Quedan " + Producto.Stock, Theme.Fuente(8f, FontStyle.Regular),
                            db, new RectangleF(x, y, ancho, 16), sf);
                }

                // nombre
                sf.Alignment = StringAlignment.Near;
                using (var ib = new SolidBrush(Theme.Ink))
                    g.DrawString(Producto.Nombre, Theme.Fuente(10.5f, FontStyle.Bold),
                        ib, new RectangleF(x, y + 18, ancho, 22), sf);
            }

            // descripcion (hasta 2 lineas)
            using (var sf2 = new StringFormat())
            {
                sf2.Trimming = StringTrimming.EllipsisWord;
                sf2.FormatFlags = StringFormatFlags.LineLimit;
                using (var mb = new SolidBrush(Theme.Muted))
                    g.DrawString(Producto.Descripcion, Theme.Fuente(8.5f, FontStyle.Regular),
                        mb, new RectangleF(x, y + 42, ancho, 34), sf2);
            }

            // precio + boton
            Rectangle btn = BotonRect();
            using (var sf3 = new StringFormat(StringFormatFlags.NoWrap))
            {
                sf3.LineAlignment = StringAlignment.Center;
                using (var ib = new SolidBrush(Theme.Ink))
                    g.DrawString(Theme.Moneda(Producto.Precio), Theme.Fuente(12f, FontStyle.Bold),
                        ib, new RectangleF(x, btn.Y, ancho - btn.Width - 4, btn.Height), sf3);
            }

            Color fondoBtn;
            Color textoBtn = Color.White;
            if (agotado)
            {
                fondoBtn = Theme.Soft;
                textoBtn = Theme.Muted;
            }
            else if (_botonDown)
                fondoBtn = Theme.AccentDown;
            else if (_botonHover)
                fondoBtn = Theme.AccentHover;
            else
                fondoBtn = Theme.Accent;

            using (GraphicsPath bp = Theme.Redondo(new RectangleF(btn.X, btn.Y, btn.Width, btn.Height), 10))
            using (var bb = new SolidBrush(fondoBtn))
                g.FillPath(bb, bp);

            TextRenderer.DrawText(g, agotado ? "No disponible" : "+  Agregar", Theme.Fuente(9f, FontStyle.Bold),
                btn, textoBtn,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        private void DibujarPildora(Graphics g, string texto, float x, float y, bool centrada)
        {
            Font f = Theme.Fuente(8f, FontStyle.Bold);
            Size t = TextRenderer.MeasureText(texto, f);
            float w = t.Width + 18;
            float h = 22;
            var r = centrada ? new RectangleF(x - w / 2f, y - h / 2f, w, h) : new RectangleF(x, y, w, h);

            using (GraphicsPath p = Theme.Redondo(r, h / 2f))
            using (var b = new SolidBrush(centrada ? Theme.Muted : Theme.Ink))
                g.FillPath(b, p);

            TextRenderer.DrawText(g, texto, f, Rectangle.Round(r), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
