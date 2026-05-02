using System;
using System.Collections.Generic;

class Program
{
    // =========================
    // FUNCIONES BÁSICAS
    // =========================

    static void MostrarLinea(char c, int n)
    {
        for (int i = 0; i < n; i++)
            Console.Write(c);
        Console.WriteLine();
    }

    static bool EsPar(int n)
    {
        return n % 2 == 0;
    }

    static int Factorial(int n)
    {
        int f = 1;
        for (int i = 1; i <= n; i++)
            f *= i;
        return f;
    }

    static double MaxDe3(double a, double b, double c)
    {
        return Math.Max(a, Math.Max(b, c));
    }

    static double ConvTemp(double c)
    {
        return (c * 9 / 5) + 32;
    }

    static double AreaRect(double b, double h)
    {
        return b * h;
    }

    // =========================
    // RETO FINAL
    // =========================

    static double LeerNota()
    {
        while (true)
        {
            Console.Write("Ingresa nota (0-20): ");
            string entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("⚠️ No puede estar vacío");
                continue;
            }

            if (double.TryParse(entrada, out double n))
            {
                if (n >= 0 && n <= 20)
                    return n;
                else
                    Console.WriteLine("⚠️ Fuera de rango (0-20)");
            }
            else
            {
                Console.WriteLine("⚠️ Ingresa un número válido");
            }
        }
    }

    static bool EsAprobado(double n)
    {
        return n >= 11;
    }

    static string Clasificar(double n)
    {
        if (n >= 17) return "Excelente";
        else if (n >= 14) return "Bueno";
        else if (n >= 11) return "Aprobado";
        else return "Desaprobado";
    }

    static double CalcularPromedio(double suma, int n)
    {
        return suma / n;
    }

    // =========================
    // MAIN
    // =========================

    static void Main()
    {
        Console.WriteLine("=== PRUEBAS ===");

        MostrarLinea('*', 10);
        Console.WriteLine("Es par: " + EsPar(4));
        Console.WriteLine("Factorial: " + Factorial(5));
        Console.WriteLine("Max de 3: " + MaxDe3(3, 7, 5));
        Console.WriteLine("Fahrenheit: " + ConvTemp(30));
        Console.WriteLine("Área rect: " + AreaRect(5, 4));

        Console.WriteLine("\n=== RETO FINAL ===");

        List<double> notas = new List<double>();

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\nNota {i + 1}:");
            notas.Add(LeerNota());
        }

        double suma = 0;
        foreach (var n in notas)
            suma += n;

        double prom = CalcularPromedio(suma, notas.Count);
        double mayor = Math.Max(Math.Max(notas[0], notas[1]), Math.Max(notas[2], Math.Max(notas[3], notas[4])));
        double menor = Math.Min(Math.Min(notas[0], notas[1]), Math.Min(notas[2], Math.Min(notas[3], notas[4])));

        int aprobados = 0;
        foreach (var n in notas)
            if (EsAprobado(n)) aprobados++;

        Console.WriteLine("\n--- RESULTADOS ---");
        Console.WriteLine("Promedio: " + Math.Round(prom, 2));
        Console.WriteLine("Mayor: " + mayor);
        Console.WriteLine("Menor: " + menor);
        Console.WriteLine("Aprobados: " + aprobados);

        Console.WriteLine("\nClasificaciones:");
        foreach (var n in notas)
            Console.WriteLine(n + " -> " + Clasificar(n));
    }
}