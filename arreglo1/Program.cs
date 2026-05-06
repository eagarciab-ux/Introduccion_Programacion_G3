int[] edades = new int[10];
int suma = 0; 


for (int i = 0; i < edades.Length; ) 
{
    Console.WriteLine("Digite la edad " + (i + 1) + ":");
    try 
    {
        edades[i] = int.Parse(Console.ReadLine());
        suma += edades[i];
        i++;
    }
    catch
    {
        Console.WriteLine("Entrada invalida. Por favor, ingrese un numero entero");
    }
}
double promedio = (double)suma / edades.Length;

int maximo = edades[0];
int minimo = edades[0];
for (int i = 1; i < edades.Length; i++)
{
    if (edades[i] > maximo) maximo = edades[i];
    if (edades[i] < minimo) minimo = edades[i];
}
Console.WriteLine($"Promedio: {promedio}");
Console.WriteLine($"Máximo: {maximo}");
Console.WriteLine($"Mínimo: {minimo}");