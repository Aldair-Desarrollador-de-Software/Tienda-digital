using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TiendaDigital
{
    public enum EstiloBoton
    {
        Primario,
        Secundario,
        Fantasma
    }

    /// <summary>Botón plano con esquinas redondeadas y estados hover / pressed.</summary>
    public class FlatButton : Control
    {
        private bool _hover;
        private bool _down;
        private EstiloBoton _estilo = EstiloBoton.Primario;
        private int _radio = 10;

        public FlatButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Size = new Size(100, 38);
            Font = Theme.Fuente(9.5f, FontStyle.Bold);
            BackColor = Theme.Surface;
        }

        public EstiloBoton Estilo
        {
            get { return _estilo; }
            set { _estilo = value; Invalidate(); }
        }

        public int Radio
        {
            get { return _radio; }
            set { _radio = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnEnabledChanged(EventArgs e)
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Suavizar(g);
            g.Clear(BackColor);

            Color relleno, texto, borde = Color.Empty;

            if (!Enabled)
            {
                relleno = Theme.Soft;
                texto = Theme.Muted;
            }
            else
            {
                switch (_estilo)
                {
                    case EstiloBoton.Primario:
                        relleno = _down ? Theme.AccentDown : (_hover ? Theme.AccentHover : Theme.Accent);
                        texto = Color.White;
                        break;
                    case EstiloBoton.Secundario:
                        relleno = _down ? Theme.Border : (_hover ? Theme.Soft : Theme.Surface);
                        texto = Theme.Ink;
                        borde = Theme.Border;
                        break;
                    default:
                        relleno = _down ? Theme.Border : (_hover ? Theme.Soft : BackColor);
                        texto = _hover ? Theme.Ink : Theme.Muted;
                        break;
                }
            }

            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath gp = Theme.Redondo(r, _radio))
            using (var b = new SolidBrush(relleno))
            {
                g.FillPath(b, gp);
                if (borde != Color.Empty)
                    using (var pen = new Pen(borde)) g.DrawPath(pen, gp);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
