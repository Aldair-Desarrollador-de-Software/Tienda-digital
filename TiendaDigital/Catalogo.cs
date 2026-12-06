using System.Collections.Generic;
using System.Linq;

namespace TiendaDigital
{
    public class Catalogo
    {
        private readonly List<Producto> _productos = new List<Producto>();

        public Catalogo()
        {
            _productos.Add(new Producto(1, "Antivirus Total 1 año", "Software", "Protección completa para 3 equipos durante 12 meses.", 449.00m, 50));
            _productos.Add(new Producto(2, "Suite de Oficina", "Software", "Procesador de texto, hojas de cálculo y presentaciones.", 1299.00m, 30));
            _productos.Add(new Producto(3, "Editor de Fotos Pro", "Software", "Edición de imágenes con filtros, capas y retoque.", 899.00m, 4));
            _productos.Add(new Producto(4, "eBook: Aprende C#", "Libros", "Guía práctica de C# desde cero, con ejercicios (PDF).", 199.00m, 100));
            _productos.Add(new Producto(5, "eBook: Bases de Datos", "Libros", "Modelado, normalización y SQL con ejemplos (PDF).", 179.00m, 100));
            _productos.Add(new Producto(6, "Curso de Programación Web", "Cursos", "40 horas de video con proyectos y ejercicios prácticos.", 799.00m, 40));
            _productos.Add(new Producto(7, "Curso de Excel Avanzado", "Cursos", "Tablas dinámicas, macros y tableros de control.", 599.00m, 40));
            _productos.Add(new Producto(8, "Paquete de Iconos", "Recursos", "1,000 iconos vectoriales listos para tus proyectos.", 149.00m, 200));
            _productos.Add(new Producto(9, "Plantillas de Presentación", "Recursos", "50 plantillas editables con diseño profesional.", 249.00m, 150));
            _productos.Add(new Producto(10, "Tarjeta de Regalo $500", "Tarjetas", "Código digital canjeable en toda la tienda.", 500.00m, 500));
            _productos.Add(new Producto(11, "Curso de Diseño UI", "Cursos", "Principios de diseño de interfaces minimalistas.", 699.00m, 0));
        }

        public IList<Producto> Todos()
        {
            return _productos;
        }

        public IList<string> Categorias()
        {
            return _productos.Select(p => p.Categoria).Distinct().OrderBy(c => c).ToList();
        }

        public IList<Producto> Buscar(string texto, string categoria)
        {
            IEnumerable<Producto> q = _productos;
            if (!string.IsNullOrEmpty(categoria))
                q = q.Where(p => p.Categoria == categoria);
            if (!string.IsNullOrWhiteSpace(texto))
            {
                string t = texto.Trim().ToLowerInvariant();
                q = q.Where(p => p.Nombre.ToLowerInvariant().Contains(t)
                              || p.Descripcion.ToLowerInvariant().Contains(t)
                              || p.Categoria.ToLowerInvariant().Contains(t));
            }
            return q.ToList();
        }
    }
}
