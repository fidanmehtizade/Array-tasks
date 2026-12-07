using System;

int[] a = { 1, 2, 3, 2, 4, 2 };
int axtaris = 2;
int say = 0;

for (int i = 0; i < a.Length; i++)
{
    if (a[i] == axtaris)
    {
        say++;
    }
}

Console.WriteLine(say);
