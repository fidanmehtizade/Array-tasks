using System;

int[] a = { 10, 20, 30, 40, 50, 60, 70 };
int n = 50;
int sol = 0;
int sag = a.Length - 1;
int indeks = -1;

while (sol <= sag)
{
    int orta = sol + (sag - sol) / 2;

    if (a[orta] == n)
    {
        indeks = orta;
        break;
    }
    else if (a[orta] < n)
        sol = orta + 1;
    else
        sag = orta - 1;
}

Console.WriteLine(indeks);
