
void crescente (int nI, int nF)
{
    if (nI <= nF)
    {
        Console.WriteLine(nI);
        crescente(nI+1, nF);
    }
}

void decrescente(int nI, int nF)
{
    if (nI <= nF)
    {
        decrescente(nI+1, nF);
        Console.WriteLine(nI);
    }
}

void impares(int nI, int nF)
{
    if (nI <= nF)
    {
        if (nI % 2 != 0)
            Console.WriteLine(nI);
        impares(nI+1, nF);
    }
}

int somatorio(int nI, int nF)
{
    if (nI > nF)
        return 0;
    return nI + somatorio(nI + 1, nF);
}

string op = "1";
while (op != "3")
{
    Console.WriteLine("MENU");
    Console.WriteLine("1 - Funções sem vetor");
    Console.WriteLine("2 - Função com vetor");
    Console.WriteLine("3 - Sair");
    Console.Write("Digite a opção desejada: ");
    op = Console.ReadLine();
    if (op == "1")
    {
        int numI, numF;
        Console.Write("Digite o número inicial: ");
        numI = Convert.ToInt32(Console.ReadLine());
        Console.Write("Digite o número final: ");
        numF = Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine("MENU 2");
        Console.WriteLine("1 - Inteiros Crescente");
        Console.WriteLine("2 - Inteiros Decrescente");
        Console.WriteLine("3 - Inteiros Ímpares");
        Console.WriteLine("4 - Somatório dos inteiros");
        Console.Write("Digite a opção desejada: ");
        string op2 = Console.ReadLine();
        if (op2 == "1")
            crescente(numI, numF);
        else if (op2 == "2")
            decrescente(numI, numF);
        else if (op2 == "3")
            impares(numI, numF);
        else if (op2 == "4")
            Console.WriteLine("Somatório: " + somatorio(numI, numF));

    }
}

