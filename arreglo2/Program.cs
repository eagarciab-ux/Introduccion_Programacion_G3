//Crea un arreglo de notas de 15 estudiatnes, luego calcula el promedio de las nootas, y los 3 primero lugares. no se puede ingresar noras menores a 0 ni mayores a 100.

int[] notas = new int[15];
int suma = 0;
double promedio = 0;

for (int i = 0; i < notas.Length; i++)
{
    try
    {
        Console.WriteLine($"Ingrese la nota del estudiante {i + 1}: ");
#pragma warning disable CS8604 // Possible null reference argument.
        int nota = int.Parse(Console.ReadLine());
#pragma warning restore CS8604 // Possible null reference argument.

        if (nota < 0 || nota > 100)
        {
            throw new ArgumentOutOfRangeException("La nota de ser entre 0 y 100.");
        }

        notas[i] = nota;
        suma += nota;
        
     } 
     catch(FormatException)
     {
        Console.WriteLine("Entrada no valida. Porfavor, ingrese un numero entero.");
        i--; // Decrementar para volver a pedir la nota del mismo estudiante       
     }
     catch (Exception ex)
    {
     Console.WriteLine($"Ocurrió un error: {ex.Message}");
   
    }      
}foreach(int nota in notas)
{
    suma += nota;
}

promedio = suma / notas.Length;

Console.WriteLine($"Promedio: {promedio}");