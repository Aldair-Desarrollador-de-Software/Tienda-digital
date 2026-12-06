using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TiendaDigital
{
    public class CheckoutForm : Form
    {
        private readonly CampoTexto _nombre = new CampoTexto();
        private readonly CampoTexto _correo = new CampoTexto();
        private readonly List<Chip> _metodos = new List<Chip>();
        private readonly Label _error = new Label();

        public string Cliente { get { return _nombre.Texto.Trim(); } }
        public string Correo { get { return _correo.Texto.Trim(); } }

        public string MetodoPago
        {
            get
            {
                foreach (Chip c in _metodos)
                    if (c.Seleccionado) return c.Text;
                return "";
            }
        }

        public CheckoutForm(Carrito carrito)
        {
            Text = "Finalizar compra";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Surface;
            Font = Theme.Fuente(9f, FontStyle.Regular);
            ClientSize = new Size(480, 500);

            var titulo = new Label();
            titulo.Text = "Finalizar compra";
            titulo.Font = Theme.Fuente(17f, FontStyle.Bold);
            titulo.ForeColor = Theme.Ink;
            titulo.AutoSize = true;
            titulo.Location = new Point(26, 20);

            int articulos = 0;
            foreach (LineaCarrito l in carrito.Lineas) articulos += l.Cantidad;

            var resumen = new Label();
            resumen.Text = articulos + (articulos == 1 ? " artículo" : " artículos") + "  ·  Total " +
                           Theme.Moneda(carrito.Total) + " (IVA incluido)";
            resumen.Font = Theme.Fuente(10f, FontStyle.Regular);
            resumen.ForeColor = Theme.Muted;
            resumen.AutoSize = true;
            resumen.Location = new Point(28, 58);

            _nombre.Placeholder = "Ej. María López";
            _nombre.BackColor = Theme.Surface;
            _nombre.SetBounds(28, 118, 424, 44);

            _correo.Placeholder = "tucorreo@ejemplo.com";
            _correo.BackColor = Theme.Surface;
            _correo.SetBounds(28, 198, 424, 44);

            var flowPago = new FlowLayoutPanel();
            flowPago.Location = new Point(28, 278);
            flowPago.AutoSize = true;
            flowPago.WrapContents = false;
            flowPago.BackColor = Theme.Surface;
            foreach (string m in new[] { "Tarjeta", "PayPal", "SPEI" })
            {
                var chip = new Chip(m);
                chip.BackColor = Theme.Surface;
                chip.Click += delegate(object s, EventArgs e)
                {
                    foreach (Chip c in _metodos) c.Seleccionado = (c == s);
                };
                _metodos.Add(chip);
                flowPago.Controls.Add(chip);
            }
            _metodos[0].Seleccionado = true;

            _error.ForeColor = Theme.Danger;
            _error.Font = Theme.Fuente(9f, FontStyle.Regular);
            _error.SetBounds(28, 332, 424, 20);

            var nota = new Label();
            nota.Text = "Demostración: no se procesa ningún pago real ni se guardan datos de tarjeta.";
            nota.ForeColor = Theme.Muted;
            nota.Font = Theme.Fuente(8.5f, FontStyle.Regular);
            nota.SetBounds(28, 356, 424, 20);

            var btnConfirmar = new FlatButton();
            btnConfirmar.Text = "Confirmar pago · " + Theme.Moneda(carrito.Total);
            btnConfirmar.Font = Theme.Fuente(11f, FontStyle.Bold);
            btnConfirmar.Radio = 12;
            btnConfirmar.SetBounds(28, 392, 424, 48);
            btnConfirmar.Click += delegate { Confirmar(); };

            var btnCancelar = new FlatButton();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Estilo = EstiloBoton.Fantasma;
            btnCancelar.Font = Theme.Fuente(9.5f, FontStyle.Regular);
            btnCancelar.SetBounds(28, 446, 424, 38);
            btnCancelar.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] {
                titulo, resumen,
                Etiqueta("Nombre completo", 96), _nombre,
                Etiqueta("Correo electrónico (aquí recibirás tus claves)", 176), _correo,
                Etiqueta("Método de pago", 256), flowPago,
                _error, nota, btnConfirmar, btnCancelar });
        }

        private static Label Etiqueta(string texto, int y)
        {
            var l = new Label();
            l.Text = texto;
            l.Font = Theme.Fuente(8.5f, FontStyle.Bold);
            l.ForeColor = Theme.Muted;
            l.SetBounds(30, y, 420, 18);
            return l;
        }

        private void Confirmar()
        {
            if (Cliente.Length < 3)
            {
                _error.Text = "Escribe tu nombre completo.";
                _nombre.EnfocarCampo();
                return;
            }

            int arroba = Correo.IndexOf('@');
            if (arroba < 1 || Correo.IndexOf('.', arroba) < arroba + 2 || Correo.EndsWith("."))
            {
                _error.Text = "Escribe un correo electrónico válido.";
                _correo.EnfocarCampo();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Confirmar();
                return true;
            }
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
