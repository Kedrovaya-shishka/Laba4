//Лабораторная 4.2
//Средний
const int n = 5;
int[,] B = new int[n, n];
Random rand = new Random();
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        B[i, j] = rand.Next(-5, 6);
        Console.Write($"{B[i, j],4}");
    }
    Console.WriteLine();
}
long p = 1;
int count = 0;
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        if (i + j > n - 1) 
        {
            p *= B[i, j];
            count++;
        }
    }
}
if (count == 0)
    Console.WriteLine("Нет элементов ниже левой диагонали.");
else
    Console.WriteLine($"Произведение элементов ниже левой диагонали: {p}");