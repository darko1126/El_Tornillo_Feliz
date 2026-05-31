using El_Tornillo_Feliz.Models;

namespace El_Tornillo_Feliz.Helpers
{
    public static class DataStore
    {
        public static List<Producto> Productos { get; set; } = new();
        public static List<Cliente> Clientes { get; set; } = new();
        public static List<Venta> Ventas { get; set; } = new();

        private static int _nextProductoId = 1;
        private static int _nextClienteId = 1;
        private static int _nextVentaId = 1;

        public static int NextProductoId => _nextProductoId++;
        public static int NextClienteId => _nextClienteId++;
        public static int NextVentaId => _nextVentaId++;

        public static void Inicializar()
        {
            Productos = new List<Producto>
            {
                new Producto { Id = NextProductoId, Nombre = "Martillo",         Precio = 15000, Stock = 25  },
                new Producto { Id = NextProductoId, Nombre = "Destornillador",   Precio = 8000,  Stock = 40  },
                new Producto { Id = NextProductoId, Nombre = "Tornillos (caja)", Precio = 5000,  Stock = 100 },
                new Producto { Id = NextProductoId, Nombre = "Clavos (kg)",      Precio = 3500,  Stock = 50  },
                new Producto { Id = NextProductoId, Nombre = "Taladro",          Precio = 85000, Stock = 10  },
                new Producto { Id = NextProductoId, Nombre = "Sierra",           Precio = 25000, Stock = 15  },
                new Producto { Id = NextProductoId, Nombre = "Llave inglesa",    Precio = 18000, Stock = 20  },
                new Producto { Id = NextProductoId, Nombre = "Pintura (galón)",  Precio = 45000, Stock = 30  },
            };

            Clientes = new List<Cliente>
            {
                new Cliente { Id = NextClienteId, Nombre = "Juan Pérez",     Telefono = "555-1234" },
                new Cliente { Id = NextClienteId, Nombre = "María González", Telefono = "555-5678" },
                new Cliente { Id = NextClienteId, Nombre = "Carlos Ramírez", Telefono = "555-9012" },
                new Cliente { Id = NextClienteId, Nombre = "Ana López",      Telefono = "555-3456" },
                new Cliente { Id = NextClienteId, Nombre = "Pedro Martínez", Telefono = "555-7890" },
            };

            Ventas = new List<Venta>();
        }
    }
}