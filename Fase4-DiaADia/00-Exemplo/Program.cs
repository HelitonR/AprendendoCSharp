using System.Text.Json;

List<Gasto> gastos =
[
    new("Mercado", "Comida", 250.90m),
    new("Ônibus", "Transporte", 90m),
    new("Pizza", "Comida", 65m)
];

// LINQ: filtrar, ordenar, agrupar e somar
var caros = gastos.Where(g => g.Valor > 80).OrderByDescending(g => g.Valor);
foreach (var g in caros)
{
    Console.WriteLine($"{g.Descricao}: {g.Valor}");
}

foreach (var grupo in gastos.GroupBy(g => g.Categoria))
{
    Console.WriteLine($"{grupo.Key}: {grupo.Sum(g => g.Valor)}");
}

// Salvar em arquivo e ler de volta
await File.WriteAllTextAsync("gastos.json", JsonSerializer.Serialize(gastos));

string json = await File.ReadAllTextAsync("gastos.json");
var lidos = JsonSerializer.Deserialize<List<Gasto>>(json) ?? [];
Console.WriteLine($"{lidos.Count} gastos carregados");

record Gasto(string Descricao, string Categoria, decimal Valor);
