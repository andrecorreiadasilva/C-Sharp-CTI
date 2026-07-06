string? nAlunos;
int n;

double leitura(int i, int nG)
{
    string? valor;
    double n;
    do
    {
        Console.WriteLine("Digite a nota " + nG + " do aluno " + i + ": ");
        valor = Console.ReadLine();
        Double.TryParse(valor, out n);
        if (n < 0 || n > 10)
        {
            Console.WriteLine("Nota inválida digitada. Tente novamente.");
        }
    } while (n < 0 || n > 10);
    return n;
}

do
{
    Console.WriteLine("Digite o número de alunos a serem lidos: ");
    nAlunos = Console.ReadLine();
    Int32.TryParse(nAlunos, out n);
    if (n <= 0)
        Console.WriteLine("Número inválido digitado. Tente novamente.");
} while (n <= 0);

double[] notasG1 = new double[n];
double[] notasG2 = new double[n];
double[] notasMedia = new double[n];


for (int i = 0; i < n; i++)
{
    Console.WriteLine("");
    notasG1[i] = leitura(i + 1, 1);
    notasG2[i] = leitura(i + 1, 2);
    notasMedia[i] = (notasG1[i] + notasG2[i]) / 2;
}

for (int i = 1; i <= n; i++)
{
    Console.WriteLine("");
    Console.WriteLine("Nota G1 do aluno " + i + ": " + String.Format("{0:.#}", notasG1[i - 1]));
    Console.WriteLine("Nota G2 do aluno " + i + ": " + String.Format("{0:.#}", notasG2[i - 1]));
    Console.WriteLine("Nota média do aluno " + i + ": " + String.Format("{0:.#}", notasMedia[i-1]));
}