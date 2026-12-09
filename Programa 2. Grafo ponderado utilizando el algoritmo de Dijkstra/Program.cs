namespace Programa2_Grafo
{
    class Program
    {
        static void Main(string[] args)
        {
            Grafo grafo = new Grafo();
            int opcion, origen, destino;

            do
            {
                Console.Clear();
                Console.WriteLine("\n=== GRAFO Y DIJKSTRA ===");
                Console.WriteLine("1. Mostrar grafo");
                Console.WriteLine("2. Buscar camino mas corto");
                Console.WriteLine("3. Salir");

                Console.Write("Seleccione: ");

                while(!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 3)
                {
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    Console.Write("Seleccione: ");
                }

                switch (opcion)
                {
                    case 1:
                        grafo.MostrarGrafo();
                        Console.ReadKey();

                        break;
                    case 2:
                        grafo.MostrarCiudades();

                        Console.Write("Ciudad de origen: ");
                        while (!int.TryParse(Console.ReadLine(), out origen) || origen < 0 || origen > 4)
                        {
                            Console.WriteLine("Ciudad inválida. Intente nuevamente.");
                            Console.Write("Ingrese ciudad de origen (0-4): ");
                        }

                        Console.Write("Ciudad de destino: ");
                        while (!int.TryParse(Console.ReadLine(), out destino) || destino < 0 || destino > 4)
                        {
                            Console.WriteLine("Ciudad inválida. Intente nuevamente.");
                            Console.Write("Ingrese ciudad de destino (0-4): ");
                        }

                        if (origen >= 0 && origen < 5 && destino >= 0 && destino < 5)
                        {
                            grafo.Dijkstra(origen, destino);
                        }
                        else
                        {
                            Console.WriteLine("Seleccione una ciudad válida.");
                        }

                        Console.ReadKey();

                        break;
                }
            }
            while(opcion != 3);
        }
    }
}