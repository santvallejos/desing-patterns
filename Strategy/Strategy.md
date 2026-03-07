# Strategy

`Strategy` es un patrón de diseño comportamental que encapsula una familia de algoritmos (o comportamientos) y los hace intercambiables. El `Context` delega la ejecución a una `Strategy` concreta, permitiendo cambiar el comportamiento en tiempo de ejecución sin modificar el `Context`.

## Definición

Permite definir una interfaz común para varias implementaciones de un mismo algoritmo, de modo que el `Context` pueda usar cualquiera de ellas de forma transparente. Cada `Strategy` contiene la implementación concreta del algoritmo.

## ¿Cuándo debería usar `Strategy`?

- Cuando tienes varias formas de realizar una operación y quieres seleccionar una en tiempo de ejecución.
- Para eliminar grandes bloques de condicionales (`if/switch`) que seleccionan comportamientos.
- Cuando quieres poder probar, extender o reutilizar algoritmos de forma independiente.

## Pros y contras

Pros:
- Facilita la extensión de comportamientos sin modificar el `Context` (principio abierto/cerrado).
- Reduce la complejidad del `Context` al delegar las variaciones en clases separadas.
- Mejora la capacidad de prueba de cada algoritmo por separado.

Contras:
- Aumenta el número de clases y archivos en el proyecto.
- El cliente puede necesitar conocer las diferentes `Strategy` para seleccionarlas adecuadamente.
- Comunicación adicional/overhead por la delegación (mínimo en la mayoría de casos).
