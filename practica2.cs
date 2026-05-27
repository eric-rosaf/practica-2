using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Colegio Dios es bueno ===");
        Console.WriteLine("Calificaciones del cuatrimestre\n");

        // 1. Solicitar datos de identificación
        Console.Write("Introduce el Nombre del estudiante: ");
        string nombre = Console.ReadLine();

        Console.Write("Introduce el Apellido del estudiante: ");
        string apellido = Console.ReadLine();

        // 2. Solicitar las 4 notas convirtiéndolas a decimales
        Console.Write("Introduce la Nota 1: ");
        double nota1 = double.Parse(Console.ReadLine());

        Console.Write("Introduce la Nota 2: ");
        double nota2 = double.Parse(Console.ReadLine());

        Console.Write("Introduce la Nota 3: ");
        double nota3 = double.Parse(Console.ReadLine());

        Console.Write("Introduce la Nota 4: ");
        double nota4 = double.Parse(Console.ReadLine());

        // 3. Calcular el promedio
        double promedio = (nota1 + nota2 + nota3 + nota4) / 4;

        // 4. Determinar la nota literal usando estructuras "if / else if" básicas
        string literal = "";

        if (promedio >= 90)
        {
            literal = "A";
        }
        else if (promedio >= 80)
        {
            literal = "B";
        }
        else if (promedio >= 70)
        {
            literal = "C";
        }
        else
        {
            // Siguiendo el ejemplo de tu imagen, si saca 60 u otra menor a 70 evalúa como literal
            // (Tu tabla muestra 60 como 'F', pero la regla dice <70 = D. Pondremos 'D' por la regla o puedes cambiarlo a 'F')
            literal = "D"; 
        }

        // 5. Mostrar los resultados en el formato limpio que pide la tarea
        Console.WriteLine("\n=========================================================================");
        Console.WriteLine("Nombre\t\tApellido\tNota1\tNota2\tNota3\tNota4\tPromedio\tLiteral");
        Console.WriteLine("=========================================================================");
        Console.WriteLine($"{nombre}\t\t{apellido}\t\t{nota1}\t{nota2}\t{nota3}\t{nota4}\t{promedio}\t\t{literal}");
        Console.WriteLine("=========================================================================");

        // Mantener la consola abierta
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}