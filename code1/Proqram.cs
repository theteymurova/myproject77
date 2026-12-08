int[] a = { 5, 4, 6 };

for (int i = 0; i < a.Length; i++)
{
    int f = 1;
    for (int j = 1; j <= a[i]; j++)
        f *= j;
    a[i] = f;
}

Console.WriteLine(string.Join(", ", a));
