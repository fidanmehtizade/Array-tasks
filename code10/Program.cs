using System;

int[] a = { 12, 5, 19, 3, 8 };
int min = a[0];

for (int i = 1; i < a.Length; i++)
{
    if (a[i] < min)
    {
        min = a[i];
    }
}

Console.WriteLine(min);
