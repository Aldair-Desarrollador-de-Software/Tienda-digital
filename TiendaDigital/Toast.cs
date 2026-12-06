using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TiendaDigital
{
    /// <summary>Notificación flotante que aparece unos segundos en la parte inferior.</summary>
    public class Toast : Control
    {
        private readonly Timer _timer = new Timer();
        private string _texto = "";

        public Toast()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Visible = false;
            Font = Theme.Fuente(9.5f, FontStyle.Regular);
            BackColor = Theme.Ink;
            _timer.Interval = 2200;
            _timer.Tick += delegate { _timer.Stop(); Visible = false; };
        }

        public void Mostrar(string texto, int anchoZona)
        {
            _texto = "✓   " + texto;
            Size tam = TextRenderer.MeasureText(_texto, Font);
            Size = new Size(tam.Width + 44, 44);

            if (Parent != null)
                Location = new Point(Math.Max(8, (anchoZona - Width) / 2), Parent.ClientSize.Height - Height - 32);

            using (GraphicsPath gp = Theme.Redondo(new RectangleF(0, 0, Width, Height), Height / 2f))
                Region = new Region(gp);

            Visible = true;
            BringToFront();
            Invalidate();
            _timer.Stop();
            _timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Suavizar(g);
            g.Clear(Theme.Ink);
            TextRenderer.DrawText(g, _texto, Font, ClientRectangle, Color.White,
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
