int dato = 0;
bool datocorrecto;
int filas = 0;
int columnas = 0;
int valor = 0;
bool encontrado=false;

int Ingresar()
{
    do
    {
        Console.Write("Dato solicitado: ");
        datocorrecto = int.TryParse(Console.ReadLine(), out dato);
        if (!datocorrecto || dato < 0)
        {
            Console.WriteLine("ERROR");
        }
    } while (!datocorrecto || dato < 0);
    return dato;
}
Console.WriteLine("Ingrese el número de filas:");
Ingresar();
filas = dato;
Console.WriteLine("Ingrese el número de columna:");
Ingresar();
columnas = dato;
Console.WriteLine();
int[,] matriz = new int[filas, columnas];
Console.WriteLine("Ingrese los valores de la matriz:");
for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        Ingresar();
        matriz[i, j] = dato;
    }
}
Console.WriteLine();
Console.WriteLine("Ingresar valor a buscar:");
Ingresar();
valor = dato;
    for (int i = 0; i < filas; i++)
    {
        for (int j = 0; j < columnas; j++)
        {
            if (matriz[i, j] == valor)
            {
                Console.WriteLine("Valor encontrado en la posición " + matriz[i, j]);
                encontrado = true;
            }
            else
            {
                encontrado = false;
            }
        }
    }
if(!encontrado)
{
    Console.WriteLine("Valor no encontrado");
}