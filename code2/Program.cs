using System;

int[] a = { 3, 15, 8, 22, 6 };
int max = a[0];

for (int i = 1; i < a.Length; i++)
{
    if (a[i] > max)
    {
        max = a[i];
    }
}

Console.WriteLine(max);
