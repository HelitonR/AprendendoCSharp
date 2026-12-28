List<double> notas = [7.5, 9, 6];
notas.Add(8.5);
Console.WriteLine($"Média: {CalcularMedia(notas):F1}");

Dictionary<string, int> estoque = new()
{
    ["caneta"] = 10,
    ["caderno"] = 3
};
estoque["caneta"] -= 2;

foreach (var item in estoque)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}

Console.Write("Digite um número: ");
if (int.TryParse(Console.ReadLine(), out int numero))
{
    Console.WriteLine($"O dobro é {numero * 2}");
}
else
{
    Console.WriteLine("Isso não é um número inteiro.");
}

static double CalcularMedia(List<double> valores)
{
    double soma = 0;
    foreach (double v in valores)
    {
        soma += v;
    }
    return soma / valores.Count;
}
