Console.WriteLine("Сколько вы хотете элементов в масиве: ");
int d = Convert.ToInt32(Console.ReadLine());
int[] a = new int[d];
int n = 0;
Random r = new Random();
for (int i = 0; i < d; i++)
{
    a[i] = r.Next(-200, 200);
    if (a[i] >= -100 & a[i] <= 100)
    {
        n++;
    }
}
Console.WriteLine("Количество элементов, значения которых находятся в диапазоне от -100 до +100: " + n);