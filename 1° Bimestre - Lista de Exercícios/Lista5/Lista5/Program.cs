int[] Vet1 = new int[5];
int[] Vet2 = new int[5];

int leitura(int i, int nV)
{
    string? valor;
    int n;
    Console.WriteLine("Digite o valor " + nV + " do vetor " + i + ": ");
    valor = Console.ReadLine();
    Int32.TryParse(valor, out n);
    return n;
}

for (int i = 0; i < 5; i++)
{
    Vet1[i] = leitura(1, i);
}

Console.WriteLine("");

for (int i = 0; i < 5; i++)
{
    Vet2[i] = leitura(2, i);
}

Console.WriteLine("");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Soma dos elementos " + i + " dos vetores: " + (Vet1[i] + Vet2[i]));
}

Console.WriteLine("");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Diferença entre os elementos " + i + " dos vetores: " + (Vet1[i] - Vet2[i]));
}

Console.WriteLine("");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Produto dos elementos " + i + " dos vetores: " + (Vet1[i] * Vet2[i]));
}

Console.WriteLine("");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Divisão entre os elementos " + i + " dos vetores: " + String.Format("{0:.##}",(double)Vet1[i] / Vet2[i]));
}