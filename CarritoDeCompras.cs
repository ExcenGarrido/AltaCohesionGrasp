using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaCohesionGrasp
{
    internal class CarritoDeCompras
    {

        private List<Producto> _productos;

        public CarritoDeCompras()
        {
            _productos = new List<Producto>();
        }

        public void AgregarProducto(Producto producto)
        {
            _productos.Add(producto);
            Console.WriteLine($"✅ '{producto.Nombre}' ha sido agregado al carrito.");
        }

        public void RemoverProducto(Producto producto)
        {
            if (_productos.Remove(producto))
            {
                Console.WriteLine($"❌ '{producto.Nombre}' ha sido removido del carrito.");
            }
            else
            {
                Console.WriteLine($"⚠️ El producto '{producto.Nombre}' no se encontró en el carrito.");
            }
        }

        public decimal CalcularTotal()
        {
            // La responsabilidad de calcular el total está encapsulada aquí.
            // No necesitamos que otra clase lo haga.
            return _productos.Sum(p => p.Precio);
        }


    }
}
