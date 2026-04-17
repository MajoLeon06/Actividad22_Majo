int dato = 0;
bool datocorrecto;
int filas = 0;
int columnas = 0;
int fila = 0;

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

Console.WriteLine("Ingrese el número de filas");
Ingresar();
filas = dato;
Console.WriteLine("Ingrese el número de columnas");
Ingresar();
columnas = dato;
Console.WriteLine();
int[,] matriz = new int[filas, columnas];
Console.WriteLine("Ingrese los valores de la matriz:");
for (int i = 0; i < filas; i++)
{
    for(int j = 0; j < columnas; j++)
    {
        Ingresar();
        matriz[i, j] = dato;
    }
}
Console.WriteLine("Ingrese la fila que desea ver:");
Ingresar();
for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        if (i == dato)
        {
            Console.Write(matriz[i, j]);
        }
    }
}