using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

public class BusquedasRendimiento
{
    // Cantidad de elementos que tendrá la lista para la prueba
    private const int TamanoLista = 50000000;
    private static List<int> listaOriginal;   // Lista desordenada para la búsqueda secuencial
    private static List<int> listaOrdenada;   // Lista ordenada para la búsqueda binaria
    private static Random rng = new Random(); // Generador de números aleatorios para desordenar la lista

    public static void Main(string[] args)
    {
        Console.WriteLine("Iniciando programa de Rendimiento de Búsquedas en C#");

        // Crear la lista perfectamente ordenada de 0 a TamanoLista-1
        Console.Write($"\nGenerando {TamanoLista:N0} elementos de forma ordenada...");
        listaOrdenada = Enumerable.Range(0, TamanoLista).ToList();
        Console.WriteLine(" Listo.");

        // Crear una copia de la lista ordenada y desordenarla para la búsqueda secuencial
        Console.Write("Creando una copia desordenada para la búsqueda secuencial...");
        listaOriginal = new List<int>(listaOrdenada);
        DesordenarLista(listaOriginal);
        Console.WriteLine(" Listo.");

        // Definir los elementos clave que se usarán en las pruebas
        int mejorCaso = listaOrdenada[0]; // Primer elemento de la lista
        int indiceMedio = listaOrdenada.Count / 2; // Índice central
        int casoPromedio = listaOrdenada[indiceMedio]; // Elemento en el centro
        int indiceFinal = listaOrdenada.Count - 1; // Último índice
        int peorCasoEncontrado = listaOrdenada[indiceFinal]; // Último elemento
        int elementoNoEncontrado = 50000000; // Elemento que no está en la lista

        // Mostrar los valores clave para las pruebas
        Console.WriteLine("\n--- Valores clave para pruebas ---");
        Console.WriteLine($"1. Caso mejor (principio, índice 0): {mejorCaso:N0}");
        Console.WriteLine($"2. Caso promedio (centro, índice {indiceMedio:N0}): {casoPromedio:N0}");
        Console.WriteLine($"3. Peor caso encontrado (final, índice {indiceFinal:N0}): {peorCasoEncontrado:N0}");
        Console.WriteLine($"4. Peor caso no encontrado (fuera de rango): {elementoNoEncontrado:N0}");
        Console.WriteLine("----------------------------------");

        // Menú principal para seleccionar qué prueba realizar
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n--- Menú de pruebas ---");
            Console.WriteLine("1. Probar búsqueda secuencial (lista desordenada)");
            Console.WriteLine("2. Probar búsqueda binaria (lista ordenada)");
            Console.WriteLine("3. Comparar ambas búsquedas (mismo elemento)");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción (1-4): ");

            string opcion = Console.ReadLine();
            Console.WriteLine();

            switch (opcion)
            {
                case "1":
                    RealizarBusquedaSecuencial(listaOriginal);
                    break;

                case "2":
                    RealizarBusquedaBinaria(listaOrdenada);
                    break;

                case "3":
                    CompararBusquedas(listaOriginal, listaOrdenada);
                    break;

                case "4":
                    Console.WriteLine("Saliendo del programa...");
                    salir = true;
                    break;

                default:
                    Console.WriteLine("Opción no válida. Por favor, introduzca 1, 2, 3 o 4.");
                    break;
            }
        }
    }

    // Mezcla los elementos de la lista en un orden aleatorio usando el algoritmo Fisher-Yates
    public static void DesordenarLista(List<int> lista)
    {
        int n = lista.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            int value = lista[k];
            lista[k] = lista[n];
            lista[n] = value;
        }
    }

    // Compara ambas búsquedas para un mismo elemento y muestra los tiempos de ejecución
    public static void CompararBusquedas(List<int> listaDesordenada, List<int> listaOrdenada)
    {
        Console.Write("Introduzca el número a buscar para la comparación: ");
        if (!int.TryParse(Console.ReadLine(), out int elementoBuscado))
        {
            Console.WriteLine("Error: Entrada no válida.");
            return;
        }

        Console.WriteLine($"\n--- Resultados de la búsqueda para {elementoBuscado:N0} ---");

        // Medir tiempo de la búsqueda secuencial
        Stopwatch swSecuencial = Stopwatch.StartNew();
        int posSecuencial = BusquedaSecuencial(listaDesordenada, elementoBuscado);
        swSecuencial.Stop();

        string resultadoSecuencial = (posSecuencial != -1) ? $"Encontrado en índice {posSecuencial:N0}" : "No encontrado";
        Console.WriteLine("\n[Búsqueda Secuencial]");
        Console.WriteLine($"Resultado: {resultadoSecuencial}");
        Console.WriteLine($"Tiempo: {swSecuencial.Elapsed.TotalMilliseconds:F6} ms");

        // Medir tiempo de la búsqueda binaria
        Stopwatch swBinaria = Stopwatch.StartNew();
        int posBinaria = BusquedaBinaria(listaOrdenada, elementoBuscado);
        swBinaria.Stop();

        string resultadoBinaria = (posBinaria != -1) ? $"Encontrado en índice {posBinaria:N0}" : "No encontrado";
        Console.WriteLine("\n[Búsqueda Binaria]");
        Console.WriteLine($"Resultado: {resultadoBinaria}");
        Console.WriteLine($"Tiempo: {swBinaria.Elapsed.TotalMilliseconds:F6} ms");

        // Mostrar conclusión de eficiencia
        Console.WriteLine("\nConclusión:");
        Console.WriteLine("La búsqueda secuencial tarda más tiempo en listas grandes (O(n)),");
        Console.WriteLine("mientras que la búsqueda binaria es mucho más rápida (O(log n)).");
    }

    // Ejecuta la búsqueda secuencial pidiendo el número al usuario y mostrando resultados
    public static void RealizarBusquedaSecuencial(List<int> lista)
    {
        Console.Write("Introduzca el número a buscar: ");
        if (int.TryParse(Console.ReadLine(), out int elementoBuscado))
        {
            Stopwatch sw = Stopwatch.StartNew();
            int posicion = BusquedaSecuencial(lista, elementoBuscado);
            sw.Stop();

            if (posicion != -1)
            {
                Console.WriteLine($"\nResultado: El número {elementoBuscado:N0} se encontró en la posición {posicion:N0}.");
            }
            else
            {
                Console.WriteLine($"\nResultado: El número {elementoBuscado:N0} no se encontró.");
            }
            Console.WriteLine($"Tiempo transcurrido: {sw.Elapsed.TotalMilliseconds:F6} ms");
        }
        else
        {
            Console.WriteLine("Error: Entrada no válida.");
        }
    }

    // Implementa la búsqueda secuencial recorriendo la lista elemento por elemento
    public static int BusquedaSecuencial(List<int> lista, int elemento)
    {
        for (int i = 0; i < lista.Count; i++)
        {
            if (lista[i] == elemento)
            {
                return i;
            }
        }
        return -1;
    }

    // Ejecuta la búsqueda binaria pidiendo el número al usuario y mostrando resultados
    public static void RealizarBusquedaBinaria(List<int> listaOrdenada)
    {
        Console.Write("Introduzca el número a buscar: ");
        if (int.TryParse(Console.ReadLine(), out int elementoBuscado))
        {
            Stopwatch sw = Stopwatch.StartNew();
            int posicion = BusquedaBinaria(listaOrdenada, elementoBuscado);
            sw.Stop();

            if (posicion != -1)
            {
                Console.WriteLine($"\nResultado: El número {elementoBuscado:N0} se encontró en la posición {posicion:N0}.");
            }
            else
            {
                Console.WriteLine($"\nResultado: El número {elementoBuscado:N0} no se encontró.");
            }
            Console.WriteLine($"Tiempo transcurrido: {sw.Elapsed.TotalMilliseconds:F6} ms");
        }
        else
        {
            Console.WriteLine("Error: Entrada no válida.");
        }
    }

    // Implementa la búsqueda binaria dividiendo la lista en mitades hasta encontrar el elemento
    public static int BusquedaBinaria(List<int> lista, int elemento)
    {
        int izquierda = 0;
        int derecha = lista.Count - 1;

        while (izquierda <= derecha)
        {
            int medio = izquierda + (derecha - izquierda) / 2;

            if (lista[medio] == elemento)
            {
                return medio;
            }
            else if (lista[medio] < elemento)
            {
                izquierda = medio + 1;
            }
            else
            {
                derecha = medio - 1;
            }
        }
        return -1;
    }
}
