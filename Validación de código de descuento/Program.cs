// Pedimos la cantidad de productos agotados
Console.Write("Ingrese la cantidad de productos agotados: ");
int n = int.Parse(Console.ReadLine());

// Creamos el arreglo dinámico
string[] agotados = new string[n];

// Llenamos el arreglo con datos ingresados por el usuario
for (int i = 0; i < n; i++)
{
    Console.Write($"Ingrese el producto {i + 1}: ");
    agotados[i] = Console.ReadLine();
}

// Pedimos el producto a buscar
Console.Write("Ingrese el producto a verificar: ");
string producto = Console.ReadLine();

// Inicializamos en -1 (no encontrado)
int posicion = -1;

// Recorremos todo el arreglo (búsqueda secuencial)
for (int i = 0; i < agotados.Length; i++)
{
    if (agotados[i] == producto)
    {
        posicion = i;
        break; // Detenemos cuando lo encontramos
    }
}

// Mostramos resultado
if (posicion != -1)
{
    Console.WriteLine("El producto está AGOTADO en la posición: " + posicion);
}
else
{
    Console.WriteLine("El producto está DISPONIBLE");
}