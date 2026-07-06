double[] salarios = new double[10];
double maiorValor = 0;
double leitura(int i)
{
    string? valor;
    double n;
    do
    {
        Console.WriteLine("Digite o valor do salário " + i + ": ");
        valor = Console.ReadLine();
        Double.TryParse(valor, out n);
        if (n < 0)
        {
            Console.WriteLine("Salário negativo digitado. Tente novamente.");
        }
    } while (n < 0);
    return n;
}

for (int i = 0; i < 10; i++)
{
    salarios[i] = leitura(i+1);
}

foreach (double i in salarios)
{
    if (i > maiorValor)
        maiorValor = i;
}

Console.WriteLine("Maior salário: R$" + String.Format("{0:.##}",maiorValor));
