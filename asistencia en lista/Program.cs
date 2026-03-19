// Arreglo con nombres de estudiantes
string[] nombres = { "Ana", "Luis", "Carlos", "Marta" };

// Nombre a buscar
string nombreBuscado = "Carlos";

// Variable para saber si se encontró
bool encontrado = false;

// Recorremos todo el arreglo
for (int i = 0; i < nombres.Length; i++)
{
    // Comparamos cada elemento
    if (nombres[i] == nombreBuscado)
    {
        encontrado = true;
        break; // Detenemos el ciclo si lo encontramos
    }
}

// Resultado
if (encontrado)
    Console.WriteLine("El estudiante asistió");
else
    Console.WriteLine("El estudiante no asistió"); 