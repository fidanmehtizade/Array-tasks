using System;

int[] a = { 3, -4, 0, 7, -1 };

for (int i = 0; i < a.Length; i++)
{
    if (a[i] >= 0)
    {
        a[i] = a[i] + 2;
    }
}

for (int i = 0; i < a.Length; i++)
{
    Console.Write(a[i] + " ");
}
