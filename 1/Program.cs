int valor = 0;
int dato = 0;
int filas = 0;
int columnas = 0;
bool datocorrecto;
bool valorcorrecto;

int Ingresar()
{
    do
    {
        Console.Write("Dato solicitado: ");
        datocorrecto = int.TryParse(Console.ReadLine(), out dato);
        if(!datocorrecto || dato<0)
        {
            Console.WriteLine("ERROR");
        }
    } while (!datocorrecto || dato < 0);
    return dato;
}

Console.WriteLine("Ingrese el número de filas:");
Ingresar();
filas = dato;
Console.WriteLine("Ingresar el número de columnas:");
Ingresar();
columnas = dato;
int[,] matriz = new int[filas, columnas];
Console.WriteLine("Ingrese los valores de la matriz");
for(int i=0; i<filas; i++)
{
    for(int j=0; j<columnas; j++)
    {
        Ingresar();
        matriz[i, j] = dato;
    }
}
Console.WriteLine("MATRIZ");
for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        Console.Write(matriz[i,j]+" ");
    }
    Console.WriteLine();
}