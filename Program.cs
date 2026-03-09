using desing_patters.Strategy.Project;

bool running = true;
while (running)
{
    Console.WriteLine("\n=== Design Patterns ===");
    Console.WriteLine("Seleccione un proyecto:");
    Console.WriteLine("1. Strategy - Procesador de Ventas");
    Console.WriteLine("0. Salir");
    Console.Write("Opción: ");

    switch (Console.ReadLine())
    {
        case "1":
            new ProcessReport().Run();
            break;
        case "0":
            running = false;
            break;
        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
}
