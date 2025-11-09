//Лабораторная 4.1
//Средний уровень
Random rand = new Random();
int n = rand.Next(10, 21);
int[] mas = new int[n];
for (int i = 0; i < mas.Length; i++)
{
    mas[i] = rand.Next(-10, 11);
    Console.Write(mas[i] + " ");
}
Console.WriteLine();
int count = 0;
for (int i = 1; i < mas.Length - 1; i++)
{
    if (mas[i] > mas[i - 1] && mas[i] >= mas[i + 1])
        count++;
}
if (mas[n - 1] > mas[n - 2])
    count++;
Console.WriteLine($"Количество участков монотонного возрастания: {count}");
