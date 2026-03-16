using System;

Console.Write("Digite o valor de n (1 dígito): ");
int n = Console.Read() - '0';

cubos(n);

void cubos(int n)
{
    cubos_rec(1, n);
}

void cubos_rec(int i, int n)
{
    if (i > n) return;
    Console.WriteLine(i * i * i);
    cubos_rec(i + 1, n);
}
