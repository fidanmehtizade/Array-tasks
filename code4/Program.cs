using System;

int n = 16;
int x = n;

while (x > 1 && x % 2 == 0)
{
    x = x / 2;
}

if (x == 1)
    Console.WriteLine(n + " 2-nin qüvvətidir");
else
    Console.WriteLine(n + " 2-nin qüvvəti deyil");
