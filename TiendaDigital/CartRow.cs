using System;
using System.Drawing;
using System.Windows.Forms;

namespace TiendaDigital
{
    /// <summary>Fila del carrito: nombre, subtotal y selector de cantidad (− / +).</summary>
    public class CartRow : Control
    {
        private const int Margen = 24;

        private readonly FlatButton _menos;
        private readonly FlatButton _mas;

        public LineaCarrito Linea { get; private set; }
        public event EventHandler Menos;
        public event EventHandler Mas;

        public CartRow(LineaCarrito linea)
        {
            Linea = linea;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 88;
            Margin = new Padding(0);
            BackColor = Theme.Surface;

            _menos = CrearBoton("−", Margen);
            _mas = CrearBoton("+", Margen + 66);
            _menos.Click += delegate { if (Menos != null) Menos(this, EventArgs.Empty); };
            _mas.Click += delegate { if (Mas != null) Mas(this, EventArgs.Empty); };
            Controls.Add(_menos);
            Controls.Add(_mas);
        }

        private static FlatButton CrearBoton(string texto, int x)
        {
            var b = new FlatButton();
            b.Text = texto;
            b.Estilo = EstiloBoton.Secundario;
            b.Radio = 8;
            b.Size = new Size(28, 28);
            b.Location = new Point(x, 44);
            b.Font = Theme.Fuente(11f, FontStyle.Bold);
            b.BackColor = Theme.Surface;
            return b;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Suavizar(g);
            g.Clear(BackColor);

            float derecha = Width - Margen;

            using (var sf = new StringFormat(StringFormatFlags.NoWrap))
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;

                // subtotal (derecha)
                sf.Alignment = StringAlignment.Far;
                using (var ib = new SolidBrush(Theme.Ink))
                    g.DrawString(Theme.Moneda(Linea.Subtotal), Theme.Fuente(10.5f, FontStyle.Bold),
                        ib, new RectangleF(derecha - 100, 14, 100, 22), sf);

                // nombre (izquierda)
                sf.Alignment = StringAlignment.Near;
                using (var ib = new SolidBrush(Theme.Ink))
                    g.DrawString(Linea.Producto.Nombre, Theme.Fuente(10f, FontStyle.Bold),
                        ib, new RectangleF(Margen, 14, Math.Max(10, Width - Margen * 2 - 108), 22), sf);

                // cantidad (centro del selector)
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                using (var ib = new SolidBrush(Theme.Ink))
                    g.DrawString(Linea.Cantidad.ToString(), Theme.Fuente(10f, FontStyle.Bold),
                        ib, new RectangleF(Margen + 30, 44, 36, 28), sf);

                // precio unitario
                sf.Alignment = StringAlignment.Far;
                using (var mb = new SolidBrush(Theme.Muted))
                    g.DrawString(Theme.Moneda(Linea.Producto.Precio) + " c/u", Theme.Fuente(8.5f, FontStyle.Regular),
                        mb, new RectangleF(derecha - 140, 44, 140, 28), sf);
            }

            using (var pen = new Pen(Theme.Border))
                g.DrawLine(pen, Margen, Height - 1, derecha, Height - 1);
        }
    }
}
