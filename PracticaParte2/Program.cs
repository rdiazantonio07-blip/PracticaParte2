using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int cantidadPersonas = ObtenerCantidadPersonas();

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Captura de datos
        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad;
            while (true)
            {
                Console.Write("Edad: ");
                if (int.TryParse(Console.ReadLine(), out edad) && edad >= 0)
                {
                    edades.Add(edad);
                    break;
                }
                Console.WriteLine("⚠️ Edad inválida. Ingrese un número válido.");
            }
        }

        // Caso especial: solo una persona
        if (cantidadPersonas == 1)
        {
            Console.WriteLine("\n--- Resultado ---");
            Console.WriteLine($"Nombre: {nombres[0]}");
            Console.WriteLine($"Edad: {edades[0]}");

            if (EsMayorDeEdad(edades[0]))
                Console.WriteLine("Es MAYOR de edad.");
            else
                Console.WriteLine("Es MENOR de edad.");

            return;
        }

        // Mostrar lista general
        Console.WriteLine("\n--- Lista General ---");
        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"{nombres[i]} - {edades[i]} años");
        }

        // Clasificación
        List<string> mayores = new List<string>();
        List<string> menores = new List<string>();

        for (int i = 0; i < cantidadPersonas; i++)
        {
            if (EsMayorDeEdad(edades[i]))
                mayores.Add($"{nombres[i]} - {edades[i]} años");
            else
                menores.Add($"{nombres[i]} - {edades[i]} años");
        }

        // Mostrar resultados usando el procedimiento
        MostrarLista("Personas MAYORES de edad", mayores);
        MostrarLista("Personas MENORES de edad", menores);
    }

    // -----------------------------------
    // FUNCIÓN 1: Devuelve un entero
    // -----------------------------------
    static int ObtenerCantidadPersonas()
    {
        int cantidad;

        while (true)
        {
            Console.Write("Ingrese la cantidad de personas a registrar: ");
            if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 1)
                return cantidad;

            Console.WriteLine("⚠️ Valor inválido. Ingrese un número mayor o igual a 1.");
        }
    }

    // -----------------------------------
    // FUNCIÓN 2: Devuelve verdadero o falso
    // -----------------------------------
    static bool EsMayorDeEdad(int edad)
    {
        return edad >= 18;
    }

    // -----------------------------------
    // PROCEDIMIENTO: No devuelve nada
    // -----------------------------------
    static void MostrarLista(string titulo, List<string> lista)
    {
        if (lista.Count > 0)
        {
            Console.WriteLine($"\n--- {titulo} ---");

            foreach (string persona in lista)
            {
                Console.WriteLine(persona);
            }
        }
    }
}
