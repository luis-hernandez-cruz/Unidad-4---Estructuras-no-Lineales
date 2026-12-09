// Programa que permita administrar números enteros mediante un árbol binario de búsqueda

namespace Programa1_Arbol
{
    class Program
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion, numero;

            do
            {
                Console.Clear();
                Console.WriteLine("=== ARBOL BINARIO ===");
                Console.WriteLine("1. Insertar");
                Console.WriteLine("2. Buscar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Recorrido Preorden");
                Console.WriteLine("5. Recorrido Inorden");
                Console.WriteLine("6. Recorrido Postorden");
                Console.WriteLine("7. Salir");

                Console.Write("Seleccione una opción: ");
                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 7)
                {
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    Console.Write("Seleccione una opción: ");
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Número a insertar: ");
                        if(int.TryParse(Console.ReadLine(), out numero))
                        {
                            arbol.Insertar(numero);
                        }
                        else
                        {
                            Console.WriteLine("Numero invalido.");
                        }
                        Console.ReadKey();

                        break;
                    case 2:
                        Console.Write("Numero a buscar: ");
                        if(int.TryParse(Console.ReadLine(), out numero))
                        {
                            Console.WriteLine(arbol.Buscar(numero)
                                ? "Numero encontrado."
                                : "Numero no encontrado.");
                        }
                        else
                        {
                            Console.WriteLine("Numero invalido.");
                        }
                        Console.ReadKey();

                        break;
                    case 3:
                        Console.Write("Numero a eliminar: ");
                        if(int.TryParse(Console.ReadLine(), out numero))
                        {
                            if (arbol.Buscar(numero))
                            {
                                arbol.Eliminar(numero);
                                Console.WriteLine("Número eliminado.");
                            }
                            else
                            {
                                Console.WriteLine("Numero invalido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Numero invalido.");
                        }
                        Console.ReadKey();

                        break;
                    case 4:
                        Console.Write("Preorden: ");
                        arbol.PreOrden(arbol.Raiz);
                        Console.WriteLine(); 
                        Console.ReadKey();

                        break;
                    case 5:
                        Console.Write("Inorden: ");
                        arbol.InOrden(arbol.Raiz);
                        Console.WriteLine();
                        Console.ReadKey();

                        break;
                    case 6:
                        Console.Write("Postorden: ");
                        arbol.PostOrden(arbol.Raiz);
                        Console.WriteLine();
                        Console.ReadKey();

                        break;
                }
            }
            while (opcion != 7);
        }
    }
}