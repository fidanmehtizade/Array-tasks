using System;

int n = 23452;
int x = n;
int say = 0;

do
{
    say++;
    x = x / 10;
} while (x != 0);

Console.WriteLine(say);
