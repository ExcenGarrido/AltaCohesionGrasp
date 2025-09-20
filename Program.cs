namespace AltaCohesionGrasp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creamos una instancia de nuestro carrito de compras.
            var miCarrito = new CarritoDeCompras();

            // Creamos algunos productos.
            var laptop = new Producto("Laptop Gamer", 1500.00M);
            var mouse = new Producto("Mouse Inalámbrico", 25.50M);

            // Agregamos los productos al carrito.
            miCarrito.AgregarProducto(laptop);
            miCarrito.AgregarProducto(mouse);

            Console.WriteLine("\n--- Resumen del Carrito ---");

            // Calculamos y mostramos el total.
            decimal total = miCarrito.CalcularTotal();
            Console.WriteLine($"💰 El total del carrito es: ${total}");

            Console.WriteLine("\n--------------------------");

            // Removemos un producto.
            miCarrito.RemoverProducto(laptop);

            // Volvemos a calcular el total.
            total = miCarrito.CalcularTotal();
            Console.WriteLine($"\n💰 El nuevo total del carrito es: ${total}");
        }
    }
}
