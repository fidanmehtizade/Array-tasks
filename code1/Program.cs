using System;

int[] a = { 4, 7, 1, 9 };
int cem = 0;

for (int i = 0; i < a.Length; i++)
{
    cem = cem + a[i];
}

Console.WriteLine(cem);
