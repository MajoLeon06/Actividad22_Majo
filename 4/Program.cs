int dato = 0;
bool datocorrecto;
int filas = 0;
int columnas = 0;
int mayor = 0;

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
        if(dato>mayor)
        {
            mayor = dato;
        }
        matriz[i, j] = dato;
    }
}
Console.WriteLine();
Console.WriteLine("Número mayor dentro de la matriz: "+mayor);