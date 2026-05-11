// una libreria necesita registrar las ventas de libros por categoria

int[] ventas = new int[5];
int total = 0;
double promedio;
int mayor;
int categoriaMayor = 0;

// Ingresar ventas
for (int i = 0; i < ventas.Length; i++)
{
    Console.Write("Ingrese la cantidad de libros vendidos en la categoría " + (i + 1) + ": ");
    ventas[i] = int.Parse(Console.ReadLine());

    total += ventas[i];
}

// Buscar categoría con más ventas
mayor = ventas[0];

for (int i = 1; i < ventas.Length; i++)
{
    if (ventas[i] > mayor)
    {
        mayor = ventas[i];
        categoriaMayor = i;
    }
}

// Calcular promedio
promedio = (double)total / ventas.Length;

// Mostrar resultados
Console.WriteLine("Total de libros vendidos: " + total);
Console.WriteLine("Categoría con más ventas: " + (categoriaMayor + 1));
Console.WriteLine("Promedio de ventas: " + promedio);
