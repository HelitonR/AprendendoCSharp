Console.Write("Qual é o seu nome? ");
string nome = Console.ReadLine() ?? "";

Console.Write("Quantos anos você tem? ");
int idade = int.Parse(Console.ReadLine() ?? "0");

if (idade >= 18)
{
    Console.WriteLine($"{nome}, você é maior de idade.");
}
else
{
    Console.WriteLine($"{nome}, faltam {18 - idade} anos para os 18.");
}

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Contando: {i}");
}
