using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TiendaDigital
{
    /// <summary>Campo de texto redondeado con placeholder, lupa opcional y botón para borrar.</summary>
    public class CampoTexto : Control
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        private readonly TextBox _tb = new TextBox();
        private bool _enfocado;
        private bool _conLupa;
        private string _placeholder = "";

        public event EventHandler TextoCambiado;

        public CampoTexto()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(320, 44);
            BackColor = Theme.Bg;
            Cursor = Cursors.IBeam;

            _tb.BorderStyle = BorderStyle.None;
            _tb.Font = Theme.Fuente(10.5f, FontStyle.Regular);
            _tb.BackColor = Theme.Surface;
            _tb.ForeColor = Theme.Ink;
            _tb.TextChanged += delegate
            {
                Invalidate();
                if (TextoCambiado != null) TextoCambiado(this, EventArgs.Empty);
            };
            _tb.GotFocus += delegate { _enfocado = true; Invalidate(); };
            _tb.LostFocus += delegate { _enfocado = false; Invalidate(); };
            _tb.HandleCreated += delegate { AplicarPlaceholder(); };
            _tb.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape && _tb.Text.Length > 0)
                {
                    _tb.Clear();
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                }
            };
            Controls.Add(_tb);
            Reposicionar();
        }

        public string Texto
        {
            get { return _tb.Text; }
            set { _tb.Text = value; }
        }

        public string Placeholder
        {
            get { return _placeholder; }
            set { _placeholder = value ?? ""; AplicarPlaceholder(); }
        }

        public bool ConLupa
        {
            get { return _conLupa; }
            set { _conLupa = value; Reposicionar(); Invalidate(); }
        }

        public void EnfocarCampo()
        {
            _tb.Focus();
        }

        private void AplicarPlaceholder()
        {
            if (_tb.IsHandleCreated)
                SendMessage(_tb.Handle, EM_SETCUEBANNER, new IntPtr(1), _placeholder);
        }

        private void Reposicionar()
        {
            int izq = _conLupa ? 42 : 16;
            int der = 38;
            _tb.Location = new Point(izq, Math.Max(0, (Height - _tb.Height) / 2));
            _tb.Width = Math.Max(10, Width - izq - der);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Reposicionar();
        }

        private Rectangle ZonaBorrar()
        {
            return new Rectangle(Width - 36, 0, 36, Height);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (_tb.Text.Length > 0 && ZonaBorrar().Contains(e.Location))
                _tb.Clear();
            _tb.Focus();
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Suavizar(g);
            g.Clear(BackColor);

            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath gp = Theme.Redondo(r, 12))
            using (var fill = new SolidBrush(Theme.Surface))
            using (var pen = new Pen(_enfocado ? Theme.Highlight : Theme.Border, _enfocado ? 1.6f : 1f))
            {
                g.FillPath(fill, gp);
                g.DrawPath(pen, gp);
            }

            float cy = Height / 2f;

            if (_conLupa)
            {
                using (var pen = new Pen(Theme.Muted, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawEllipse(pen, 16, cy - 7, 11, 11);
                    g.DrawLine(pen, 26, cy + 4, 31, cy + 9);
                }
            }

            if (_tb.Text.Length > 0)
            {
                float cx = Width - 20;
                using (var pen = new Pen(Theme.Muted, 1.6f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, cx - 4, cy - 4, cx + 4, cy + 4);
                    g.DrawLine(pen, cx - 4, cy + 4, cx + 4, cy - 4);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            Cursor = (_tb.Text.Length > 0 && ZonaBorrar().Contains(e.Location)) ? Cursors.Hand : Cursors.IBeam;
            base.OnMouseMove(e);
        }
    }
}
