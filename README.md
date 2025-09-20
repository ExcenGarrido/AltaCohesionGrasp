# Principio GRASP: Alta Cohesión (C#)

Este repositorio contiene un ejemplo de código en C# que demuestra el principio de **Alta Cohesión**, uno de los patrones de diseño GRASP (General Responsibility Assignment Software Patterns).

---

## 💡 ¿Qué es el Principio de Alta Cohesión?

El principio de **Alta Cohesión** busca mantener las responsabilidades de una clase centradas y bien definidas. Una clase con alta cohesión realiza una única tarea o un conjunto de tareas muy relacionadas, lo que la hace más fácil de entender, mantener y reutilizar. Este enfoque reduce la complejidad del código y minimiza la posibilidad de errores.

---

## 💻 El Ejemplo

El código incluye dos clases principales que aplican este principio:

1.  **`Producto.cs`**: Esta clase tiene una alta cohesión porque su única responsabilidad es almacenar la información básica de un producto (nombre y precio). No se encarga de ninguna otra lógica, como gestionar un carrito o calcular totales.
2.  **`CarritoDeCompras.cs`**: De manera similar, esta clase se enfoca exclusivamente en la gestión del carrito. Se encarga de agregar y remover productos, y de calcular el total. La lógica para estas operaciones está encapsulada dentro de la clase, sin delegar estas responsabilidades a otros objetos.

Este diseño asegura que cada clase tenga un propósito claro, lo que hace que el sistema sea modular, fácil de modificar y con un bajo acoplamiento.

---

## 🚀 Cómo ejecutar el código

Para ejecutar este ejemplo, simplemente:

1.  Clona este repositorio en tu máquina local.
2.  Abre la solución en un entorno de desarrollo como Visual Studio o Visual Studio Code.
3.  Compila y ejecuta el proyecto. El resultado se mostrará en la consola.
