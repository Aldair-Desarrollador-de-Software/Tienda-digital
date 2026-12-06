using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

namespace TiendaDigital
{
    /// <summary>Paleta minimalista (neutros + un solo acento) y utilidades de dibujo.</summary>
    public static class Theme
    {
        public static readonly CultureInfo Mx = new CultureInfo("es-MX");

        public static readonly Color Bg = Color.FromArgb(247, 247, 248);
        public static readonly Color Surface = Color.White;
        public static readonly Color Ink = Color.FromArgb(17, 24, 39);
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);
        public static readonly Color Border = Color.FromArgb(229, 231, 235);
        public static readonly Color Soft = Color.FromArgb(243, 244, 246);
        public static readonly Color Accent = Color.FromArgb(17, 24, 39);
        public static readonly Color AccentHover = Color.FromArgb(55, 65, 81);
        public static readonly Color AccentDown = Color.FromArgb(31, 41, 55);
        public static readonly Color Highlight = Color.FromArgb(99, 102, 241);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);

        private static readonly Dictionary<string, Font> _fuentes = new Dictionary<string, Font>();

        public static Font Fuente(float tamano, FontStyle estilo)
        {
            string clave = tamano.ToString(CultureInfo.InvariantCulture) + "|" + (int)estilo;
            Font f;
            if (!_fuentes.TryGetValue(clave, out f))
            {
                f = new Font("Segoe UI", tamano, estilo, GraphicsUnit.Point);
                _fuentes[clave] = f;
            }
            return f;
        }

        public static string Moneda(decimal valor)
        {
            return valor.ToString("C", Mx);
        }

        public static void Suavizar(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static Color Mezclar(Color a, Color b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        public static GraphicsPath Redondo(RectangleF r, float radio)
        {
            var p = new GraphicsPath();
            float d = radio * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Par de colores pastel (degradado suave) para cada categoría.</summary>
        public static void Tonos(string categoria, out Color a, out Color b)
        {
            switch (categoria)
            {
                case "Software":
                    a = Color.FromArgb(238, 242, 255); b = Color.FromArgb(199, 210, 254); break;
                case "Libros":
                    a = Color.FromArgb(255, 251, 235); b = Color.FromArgb(253, 230, 138); break;
                case "Cursos":
                    a = Color.FromArgb(236, 253, 245); b = Color.FromArgb(167, 243, 208); break;
                case "Recursos":
                    a = Color.FromArgb(253, 242, 248); b = Color.FromArgb(251, 207, 232); break;
                case "Tarjetas":
                    a = Color.FromArgb(249, 250, 251); b = Color.FromArgb(209, 213, 219); break;
                default:
                    a = Soft; b = Border; break;
            }
        }

        /// <summary>Iconos lineales sencillos dibujados con GDI+ (sin imágenes externas).</summary>
        public static void DibujarIcono(Graphics g, string categoria, RectangleF area, Color color)
        {
            float cx = area.X + area.Width / 2f;
            float cy = area.Y + area.Height / 2f;

            using (var pen = new Pen(color, 2.5f))
            using (var brush = new SolidBrush(color))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                switch (categoria)
                {
                    case "Software":
                        {
                            var w = new RectangleF(cx - 32, cy - 24, 64, 48);
                            using (GraphicsPath gp = Redondo(w, 7)) g.DrawPath(pen, gp);
                            g.DrawLine(pen, w.X, w.Y + 13, w.Right, w.Y + 13);
                            g.FillEllipse(brush, w.X + 8, w.Y + 4.5f, 4, 4);
                            g.FillEllipse(brush, w.X + 16, w.Y + 4.5f, 4, 4);
                            g.DrawLines(pen, new[] {
                                new PointF(cx - 14, cy + 1), new PointF(cx - 6, cy + 8), new PointF(cx - 14, cy + 15) });
                            g.DrawLine(pen, cx, cy + 15, cx + 14, cy + 15);
                            break;
                        }
                    case "Libros":
                        {
                            var b = new RectangleF(cx - 24, cy - 30, 48, 60);
                            using (GraphicsPath gp = Redondo(b, 5)) g.DrawPath(pen, gp);
                            g.DrawLine(pen, b.X + 12, b.Y, b.X + 12, b.Bottom);
                            g.DrawLine(pen, b.X + 21, b.Y + 16, b.Right - 9, b.Y + 16);
                            g.DrawLine(pen, b.X + 21, b.Y + 27, b.Right - 9, b.Y + 27);
                            break;
                        }
                    case "Cursos":
                        {
                            g.DrawEllipse(pen, cx - 30, cy - 30, 60, 60);
                            g.FillPolygon(brush, new[] {
                                new PointF(cx - 8, cy - 16), new PointF(cx - 8, cy + 16), new PointF(cx + 16, cy) });
                            break;
                        }
                    case "Recursos":
                        {
                            float s = 26f, gap = 8f;
                            float x0 = cx - s - gap / 2f, y0 = cy - s - gap / 2f;
                            using (GraphicsPath p1 = Redondo(new RectangleF(x0, y0, s, s), 7)) g.DrawPath(pen, p1);
                            using (GraphicsPath p2 = Redondo(new RectangleF(x0 + s + gap, y0, s, s), 7)) g.FillPath(brush, p2);
                            using (GraphicsPath p3 = Redondo(new RectangleF(x0, y0 + s + gap, s, s), 7)) g.FillPath(brush, p3);
                            using (GraphicsPath p4 = Redondo(new RectangleF(x0 + s + gap, y0 + s + gap, s, s), 7)) g.DrawPath(pen, p4);
                            break;
                        }
                    case "Tarjetas":
                        {
                            var c = new RectangleF(cx - 36, cy - 24, 72, 48);
                            using (GraphicsPath gp = Redondo(c, 8)) g.DrawPath(pen, gp);
                            g.DrawLine(pen, c.X, c.Y + 15, c.Right, c.Y + 15);
                            using (GraphicsPath chip = Redondo(new RectangleF(c.X + 9, c.Bottom - 15, 20, 8), 3))
                                g.FillPath(brush, chip);
                            break;
                        }
                    default:
                        g.DrawEllipse(pen, cx - 24, cy - 24, 48, 48);
                        break;
                }
            }
        }
    }
}
