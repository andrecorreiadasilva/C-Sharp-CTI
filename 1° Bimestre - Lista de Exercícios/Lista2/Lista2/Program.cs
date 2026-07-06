double[] salarios = new double[5];
double leitura(int i)
{
    string? valor;
    double salario;
    do
    {
        Console.WriteLine("Digite o valor do salário " + i + ": ");
        valor = Console.ReadLine();
        Double.TryParse(valor, out salario);
        if (salario < 0)
        {
            Console.WriteLine("Salário negativo digitado. Tente novamente.");
        }
    } while (salario < 0);
    if (salario < 1000)
        return salario + (salario * 0.1);
    else
        return salario;
}

for (int i = 0; i < 5; i++)
{
    salarios[i] = leitura(i + 1);
}

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Salário " + i + ": R$" + String.Format("{0:.##}", salarios[i-1]));
}