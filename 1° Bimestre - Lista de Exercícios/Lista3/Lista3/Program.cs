string? qtd;
int n;
double soma = 0;

double leitura(int i)
{
    string? valor;
    double n;
    do
    {
        Console.WriteLine("Digite o valor " + i + ": ");
        valor = Console.ReadLine();
        Double.TryParse(valor, out n);
        if (n < 0)
        {
            Console.WriteLine("Valor negativo digitado. Tente novamente.");
        }
    } while (n < 0);
    return n;
}

do
{
    Console.WriteLine("Digite a quantidade de valores a serem lidos: ");
    qtd = Console.ReadLine();
    Int32.TryParse(qtd, out n);
    if (n <= 0)
        Console.WriteLine("Quantidade inválida digitada. Tente novamente.");
} while (n <= 0);

double[] valores = new double[n];

for (int i = 0; i < n; i++)
{
    valores[i] = leitura(i+1);
    soma += valores[i];
}

Console.WriteLine("Média aritmética dos valores: " + String.Format("{0:.##}",soma/n));