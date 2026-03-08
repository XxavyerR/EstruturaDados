int potencia(int x, int y)
{
    if (y == 0)
        return 1;
    return x * potencia(x, y - 1);
}

class Program
{
    static void Main()
    {
        Console.Write("Digite a base: ");
        int x = Convert.ToInt32(Console.ReadLine());
        Console.Write("Digite o expoente: ");
        int y = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Resultado: {potencia(x, y)}");
    }
}
