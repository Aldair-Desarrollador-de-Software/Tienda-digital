using System.Collections.Generic;
using System.Linq;

namespace TiendaDigital
{
    public class LineaCarrito
    {
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal
        {
            get { return Producto.Precio * Cantidad; }
        }
    }

    public class Carrito
    {
        public const decimal TasaIva = 0.16m;

        private readonly List<LineaCarrito> _lineas = new List<LineaCarrito>();

        public IList<LineaCarrito> Lineas
        {
            get { return _lineas; }
        }

        public bool EstaVacio
        {
            get { return _lineas.Count == 0; }
        }

        public decimal Subtotal
        {
            get { return _lineas.Sum(l => l.Subtotal); }
        }

        public decimal Iva
        {
            get { return decimal.Round(Subtotal * TasaIva, 2); }
        }

        public decimal Total
        {
            get { return Subtotal + Iva; }
        }

        /// <summary>Agrega una unidad. Devuelve false si no hay stock suficiente.</summary>
        public bool Agregar(Producto p)
        {
            LineaCarrito linea = _lineas.FirstOrDefault(l => l.Producto.Id == p.Id);
            int actual = linea == null ? 0 : linea.Cantidad;
            if (actual + 1 > p.Stock)
                return false;

            if (linea == null)
                _lineas.Add(new LineaCarrito { Producto = p, Cantidad = 1 });
            else
                linea.Cantidad++;
            return true;
        }

        /// <summary>Quita una unidad; si llega a cero elimina la linea.</summary>
        public void Quitar(Producto p)
        {
            LineaCarrito linea = _lineas.FirstOrDefault(l => l.Producto.Id == p.Id);
            if (linea == null) return;
            linea.Cantidad--;
            if (linea.Cantidad <= 0)
                _lineas.Remove(linea);
        }

        public void Vaciar()
        {
            _lineas.Clear();
        }
    }
}
