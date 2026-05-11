using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Puntajes Videojuego \n");
        
        int[] puntajes = new int[6];
        for (int i = 0; i < 6; i++)
        {
            Console.Write($"Partida {i+1}: ");
            while (!int.TryParse(Console.ReadLine(), out puntajes[i]))
                Console.Write(" Número inválido. Reintente: ");
        }

        int maxPuntaje = puntajes.Max();
        Console.WriteLine($"\nPuntaje más alto: {maxPuntaje}");

        Array.Sort(puntajes);
        Console.WriteLine("Puntajes ordenados:");
        for (int i = 0; i < 6; i++)
            Console.WriteLine($"  {i+1}: {puntajes[i]}");

        int mayores500 = puntajes.Count(p => p > 500);
        Console.WriteLine($"\nPuntajes > 500: {mayores500}");
        
        Console.ReadKey();
    }
}