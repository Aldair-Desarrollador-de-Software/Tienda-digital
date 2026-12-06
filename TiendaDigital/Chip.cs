using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TiendaDigital
{
    /// <summary>Etiqueta en forma de píldora, seleccionable (filtros de categoría, método de pago).</summary>
    public class Chip : Control
    {
        private bool _hover;
        private bool _seleccionado;

        public Chip(string texto)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = texto;
            Font = Theme.Fuente(9.5f, FontStyle.Regular);
            Cursor = Cursors.Hand;
            BackColor = Theme.Bg;
            Margin = new Padding(0, 0, 8, 0);
            Size = new Size(TextRenderer.MeasureText(texto, Font).Width + 34, 34);
        }

        public bool Seleccionado
        {
            get { return _seleccionado; }
            set { _seleccionado = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Suavizar(g);
            g.Clear(BackColor);

            Color relleno = _seleccionado ? Theme.Accent : (_hover ? Theme.Soft : Theme.Surface);
            Color texto = _seleccionado ? Color.White : Theme.Ink;
            Color borde = _seleccionado ? Theme.Accent : Theme.Border;

            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath gp = Theme.Redondo(r, Height / 2f))
            using (var b = new SolidBrush(relleno))
            using (var pen = new Pen(borde))
            {
                g.FillPath(b, gp);
                g.DrawPath(pen, gp);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
