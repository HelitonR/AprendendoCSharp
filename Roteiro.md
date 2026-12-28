# Roteiro de aprendizado de C#

22 de dez. de 2026 · @Heliton

São cinco fases, cerca de 10 semanas estudando 5 a 6 horas por semana. O prazo é uma estimativa para quem já programou em PHP: as fases 1 e 2 são rápidas, e o tempo maior fica para orientação a objetos e recursos próprios do C#.

| Fase | O que você aprende | Semanas | No fim, você consegue fazer |
| --- | --- | --- | --- |
| 1. Fundamentos | Variáveis, condições, repetições | 1 | Jogo de adivinhar o número |
| 2. Organizar o código | Métodos, listas, dicionários, erros | 2 a 3 | Lista de tarefas no terminal |
| 3. Orientação a objetos | Classes, interfaces, encapsulamento | 4 a 6 | Sistema de biblioteca |
| 4. C# do dia a dia | LINQ, arquivos JSON, async, testes | 7 a 8 | Controle de gastos que salva os dados |
| 5. Seu caminho | Web, jogos ou desktop | 9 a 10 | Um projeto seu, publicado no GitHub |

Em cada fase: leia a explicação, digite o exemplo (sem copiar e colar), mude algo nele e faça os exercícios. Avance quando conseguir fazer o projeto da fase sem olhar a resposta.

## Ferramentas

Com o VS Code já instalado, faltam duas coisas, ambas gratuitas para estudar: o SDK do .NET, que compila e executa o código, e a extensão C# Dev Kit.

| Ferramenta | Para quê | Quando instalar |
| --- | --- | --- |
| [SDK do .NET](https://dotnet.microsoft.com/pt-br/download) | Compilar e executar C# | Agora |
| [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) | Autocompletar, depurar e testar no VS Code | Agora |
| [Git](https://git-scm.com/) + [GitHub](https://github.com/) | Guardar versões e mostrar seus projetos | Na fase 2, se ainda não usa |
| [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) | Editor com telas visuais para WPF e Windows Forms | Só na fase 5, se escolher desktop Windows |

**Qual versão do .NET?** Tanto o .NET 10 quanto o .NET 11 servem: os dois têm [suporte até 14 de novembro de 2028](https://dotnet.microsoft.com/en-US/platform/support/policy/dotnet-core). Tudo neste roteiro funciona a partir do .NET 10.

### Seu primeiro programa

Abra o terminal do VS Code e confirme a instalação com `dotnet --version`. Se aparecer um número, crie e rode o projeto; depois, abra a pasta `OlaMundo` no VS Code:

```bash
dotnet new console -o OlaMundo
cd OlaMundo
dotnet run
```

O programa mostra `Hello, World!`. O código fica em `Program.cs`: troque o texto, rode de novo e veja a mudança. Crie um projeto novo para cada exercício.

## De PHP para C#

`if`, `for`, `while`, `foreach`, classes e interfaces funcionam de forma parecida. O que mais muda são os tipos, conferidos antes de o programa rodar.

| Em PHP | Em C# | Atenção |
| --- | --- | --- |
| `$idade = 20;` | `int idade = 20;` | A variável não muda de tipo depois |
| `echo "Oi, $nome";` | `Console.WriteLine($"Oi, {nome}");` | O `$` vem antes das aspas |
| `'texto'` | `"texto"` | Aspas simples guardam um único caractere, o `char` |
| `$a . $b` | `a + b` | O ponto acessa membros do objeto |
| `$conta->sacar(30)` | `conta.Sacar(30)` | Métodos começam com maiúscula |
| `[1, 2, 3]` | `List<int>` | Todos os itens têm o mesmo tipo |
| `['caneta' => 10]` | `Dictionary<string, int>` | Ler uma chave que não existe causa erro |
| `foreach ($itens as $item)` | `foreach (var item in itens)` | A ordem se inverte |
| `"10" == 10` é verdadeiro | Não compila | Converta antes, com `int.Parse` |
| `5 / 2` dá `2.5` | `5 / 2` dá `2` | Use `5 / 2.0` |
| `array_filter`, `array_map` | `Where`, `Select` | É o LINQ, na fase 4 |
| Composer | NuGet | `dotnet add package Nome` |
| PHPUnit | xUnit | Fase 4 |
| Laravel e Eloquent | ASP.NET Core e Entity Framework Core | Fase 5, caminho web |

**Outra diferença:** no PHP tradicional, o script começa do zero a cada requisição. Uma aplicação web em C# fica rodando, e o que está em variáveis estáticas é compartilhado entre as requisições.

## Fase 1: Fundamentos (semana 1)

Todo programa combina três ideias: guardar dados, tomar decisões e repetir ações.

**Atalho para quem já programa:** leia a comparação com PHP e o exemplo abaixo, faça o FizzBuzz e o projeto da fase. Se saírem sem dificuldade, vá para a fase 2.

- **Variável:** uma caixa com nome e tipo. Os tipos mais usados são `int` (inteiro), `double` (decimal), `decimal` (dinheiro), `string` (texto) e `bool` (verdadeiro ou falso).
- **Condição:** `if`, `else` e `switch` escolhem qual trecho executar.
- **Repetição:** use `for` quando sabe quantas vezes repetir e `while` quando depende de uma condição.
- **Entrada e saída:** `Console.ReadLine()` lê o que a pessoa digita, sempre como texto. `Console.WriteLine()` mostra na tela.

```csharp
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
```

O `$` antes do texto permite colocar variáveis entre chaves. O `?? ""` significa “se não vier nada, use texto vazio”. O `int.Parse` converte texto em número.

**Erro comum:** `=` guarda um valor, `==` compara. E `5 / 2` dá `2`, porque os dois são inteiros; use `5 / 2.0` para obter `2.5`.

### Exercícios

- [ ] Leia uma temperatura em Celsius e mostre em Fahrenheit (F = C × 1,8 + 32).
- [ ] Leia um número e diga se é par ou ímpar. Dica: `numero % 2` dá o resto da divisão.
- [ ] Mostre a tabuada de um número, de 1 a 10.
- [ ] Leia três notas, calcule a média e mostre “Aprovado” (7 ou mais), “Recuperação” (5 a 6,9) ou “Reprovado”.
- [ ] FizzBuzz: de 1 a 100, mostre “Fizz” nos múltiplos de 3, “Buzz” nos de 5 e “FizzBuzz” nos múltiplos dos dois.
- [ ] **Projeto da fase:** o programa sorteia um número de 1 a 100 e a pessoa tenta adivinhar, recebendo a dica “maior” ou “menor”. No fim, mostre o total de tentativas.

**Uma solução para o projeto** (tente antes de olhar):

```csharp
int secreto = Random.Shared.Next(1, 101); // de 1 a 100
int palpite = 0;
int tentativas = 0;

while (palpite != secreto)
{
    Console.Write("Seu palpite: ");
    palpite = int.Parse(Console.ReadLine() ?? "0");
    tentativas++;

    if (palpite < secreto) Console.WriteLine("O número é maior.");
    else if (palpite > secreto) Console.WriteLine("O número é menor.");
}

Console.WriteLine($"Acertou em {tentativas} tentativas!");
```

## Fase 2: Organizar o código (semanas 2 a 3)

Agora você divide o programa em partes reutilizáveis e trabalha com muitos dados de uma vez.

- **Método:** um bloco de código com nome, que recebe parâmetros e pode devolver um resultado. `void` significa que não devolve nada.
- **`List<T>`:** uma lista que cresce conforme a necessidade. `List<string>` guarda textos, `List<int>` guarda inteiros.
- **`Dictionary<K, V>`:** encontra um valor por uma chave, como o preço pelo nome do produto.
- **`foreach`:** percorre todos os itens de uma coleção.
- **Tratar erros:** `int.TryParse` testa se o texto é número sem quebrar o programa. `try` e `catch` capturam erros que fogem do seu controle, como um arquivo que sumiu.

```csharp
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
```

**Erro comum:** a primeira posição de uma lista é `0`. Numa lista de 3 itens, `lista[3]` causa erro; o último é `lista[2]`.

**Aprenda também o depurador:** clique na margem esquerda de uma linha para marcar um ponto de parada, aperte F5 e avance linha a linha com F10. Ver as variáveis mudando ensina mais do que adivinhar.

### Exercícios

- [ ] Crie um método `EhPrimo(int n)` que devolve `true` ou `false` e mostre os primos de 1 a 50.
- [ ] Leia 5 números para uma lista e mostre o maior, o menor e a soma, sem usar métodos prontos.
- [ ] Verifique se uma palavra é um palíndromo, como “arara”.
- [ ] Refaça o jogo da fase 1 usando `int.TryParse`, para não quebrar quando alguém digitar letras.
- [ ] Conte quantas vezes cada palavra aparece numa frase.
- [ ] **Projeto da fase:** lista de tarefas com menu para adicionar, listar, concluir, remover e sair. Use um método para cada opção e publique no GitHub.

**Uma solução para contar palavras** (tente antes de olhar):

```csharp
Console.Write("Digite uma frase: ");
string frase = Console.ReadLine() ?? "";

Dictionary<string, int> contagem = [];
foreach (string palavra in frase.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries))
{
    if (contagem.ContainsKey(palavra)) contagem[palavra]++;
    else contagem[palavra] = 1;
}

foreach (var par in contagem)
{
    Console.WriteLine($"{par.Key}: {par.Value}");
}
```

## Fase 3: Orientação a objetos (semanas 4 a 6)

Esta é a fase mais importante e a que mais confunde, então vá com calma. A ideia central: juntar os dados e as ações que mexem neles num lugar só.

- **Classe e objeto:** a classe é a planta da casa; o objeto é a casa construída. De uma classe saem quantos objetos você quiser.
- **Propriedade:** um dado do objeto, como `Titular`.
- **Construtor:** o código que roda no `new` e garante que o objeto já nasce completo.
- **Encapsulamento:** `private` protege os dados. No exemplo, ninguém altera o saldo sem passar pelas regras.
- **Interface:** um contrato. Diz o que a classe sabe fazer, sem dizer como.
- **Herança:** uma classe aproveita outra. Use só quando a frase “X é um tipo de Y” fizer sentido.

```csharp
var conta = new ContaBancaria("Ana");
conta.Depositar(100);
Console.WriteLine(conta.Sacar(30));   // True
Console.WriteLine(conta.Sacar(500));  // False
Console.WriteLine(conta.Saldo);       // 70

class ContaBancaria
{
    public string Titular { get; }
    public decimal Saldo { get; private set; }

    public ContaBancaria(string titular)
    {
        Titular = titular;
    }

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("O valor deve ser positivo.");
        }
        Saldo += valor;
    }

    public bool Sacar(decimal valor)
    {
        if (valor <= 0 || valor > Saldo) return false;
        Saldo -= valor;
        return true;
    }
}
```

**Erro comum:** `NullReferenceException` aparece quando você usa um objeto que não existe (`null`). Os avisos sublinhados pelo editor costumam apontar isso antes; não os ignore.

### Exercícios

- [ ] Crie uma classe `Produto` com nome, preço e quantidade, e um método que calcula o valor total em estoque.
- [ ] Adicione um método `Transferir` à `ContaBancaria`, que só deposita no destino se o saque der certo.
- [ ] Guarde na conta um histórico com todas as operações e mostre um extrato.
- [ ] Crie a interface `IForma` com `CalcularArea()` e as classes `Circulo` e `Retangulo`. Percorra uma lista com as duas formas.
- [ ] Refaça a lista de tarefas da fase 2 com uma classe `Tarefa`.
- [ ] **Projeto da fase:** biblioteca com `Livro`, `Leitor` e `Biblioteca`. Permita cadastrar, emprestar e devolver, e impeça emprestar um livro que já saiu.

**Uma solução para as formas** (tente antes de olhar):

```csharp
List<IForma> formas = [new Circulo(2), new Retangulo(3, 4)];

foreach (IForma forma in formas)
{
    Console.WriteLine($"{forma.GetType().Name}: {forma.CalcularArea():F2}");
}

interface IForma
{
    double CalcularArea();
}

class Circulo(double raio) : IForma
{
    public double CalcularArea() => Math.PI * raio * raio;
}

class Retangulo(double largura, double altura) : IForma
{
    public double CalcularArea() => largura * altura;
}
```

Aqui o construtor aparece na própria linha da classe, uma forma curta chamada construtor primário. O `=>` substitui as chaves e o `return` em métodos de uma linha.

## Fase 4: C# do dia a dia (semanas 7 a 8)

Estes recursos aparecem em quase todo projeto real de C#.

- **LINQ:** filtra, ordena e agrupa coleções em uma linha. `g => g.Valor > 80` lê-se “para cada g, o valor é maior que 80?”.
- **`record`:** uma classe curta, feita para guardar dados.
- **JSON:** formato de texto para salvar dados e trocá-los com outros sistemas.
- **`async` e `await`:** esperam um arquivo ou a internet sem travar o programa.
- **Testes automáticos:** código que confere o seu código. Comece com `dotnet new xunit`.
- **NuGet:** a loja de bibliotecas prontas do .NET.

```csharp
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
```

**Erro comum:** esquecer o `await`. O programa segue sem esperar o resultado, e o arquivo pode ainda não estar pronto.

### Exercícios

- [ ] De uma lista de nomes, mostre só os que começam com “A”, em ordem alfabética e em maiúsculas, com LINQ.
- [ ] Refaça “maior, menor e soma” da fase 2 usando `Max`, `Min` e `Sum`.
- [ ] Faça a biblioteca da fase 3 salvar os dados em JSON e carregá-los ao abrir.
- [ ] Use `HttpClient` para consultar um CEP no [ViaCEP](https://viacep.com.br/) e mostrar o endereço.
- [ ] Escreva 3 testes para a `ContaBancaria`: depósito válido, saque válido e saque acima do saldo.
- [ ] **Projeto da fase:** controle de gastos com descrição, categoria, valor e data. Salve em JSON e mostre o total por categoria e por mês.

**Uma solução para os nomes** (tente antes de olhar):

```csharp
string[] nomes = ["Bruno", "Ana", "Carla", "Amanda", "Beto"];

var resultado = nomes
    .Where(n => n.StartsWith('A'))
    .OrderBy(n => n)
    .Select(n => n.ToUpper());

Console.WriteLine(string.Join(", ", resultado)); // AMANDA, ANA
```

## Fase 5: Escolha seu caminho (semanas 9 a 10)

Escolha uma área só e termine um projeto nela. Vindo do PHP, web é o caminho mais natural: rotas, requisições e banco de dados já são conhecidos.

| Caminho | O que estudar | Projeto final |
| --- | --- | --- |
| Web e APIs | ASP.NET Core, SQL, Entity Framework Core | API do controle de gastos com banco de dados |
| Jogos | Unity | Jogo 2D simples, com pontuação e tela de fim |
| Desktop Windows | WPF ou Windows Forms | Controle de gastos com janelas e botões |
| Celular | .NET MAUI | Lista de tarefas no celular |

Quem vai para jogos pode começar a mexer no Unity já depois da fase 3. Conforme a versão, o Unity pode usar um C# mais antigo, e parte da sintaxe curta deste roteiro pode não funcionar lá.

### Exercícios

- [ ] Escreva em 5 linhas o que o projeto faz e o que fica de fora.
- [ ] Faça primeiro a menor versão que funciona e só depois acrescente recursos.
- [ ] Publique no GitHub com um README que explique como executar.
- [ ] Peça para outra pessoa usar e corrija o que a confundiu.

## Quando travar

1. Leia a mensagem de erro inteira; ela informa o arquivo e a linha.
2. Use o depurador e descubra em que linha o valor fica diferente do esperado.
3. Escreva em português, passo a passo, o que o programa deveria fazer.
4. Depois de uns 30 minutos, peça ajuda. Se usar IA, peça uma dica ou explicação, não o código pronto.
5. Se olhou a solução, refaça o exercício do zero no dia seguinte.

## Materiais gratuitos

- [Tutorial “Olá, mundo”](https://dotnet.microsoft.com/pt-br/learn/dotnet/hello-world-tutorial/intro), em português, para a primeira hora.
- [Página da Microsoft para aprender C#](https://dotnet.microsoft.com/pt-br/learntocode), com cursos interativos e vídeos.
- [Documentação do .NET em português](https://learn.microsoft.com/pt-br/dotnet/), para consultar sempre que surgir dúvida.
- [Certificação C# Fundamental](https://www.freecodecamp.org/learn/foundational-c-sharp-with-microsoft/), da Microsoft com o freeCodeCamp: [cerca de 35 horas de curso e uma prova de 80 questões](https://www.freecodecamp.org/news/free-microsoft-c-sharp-certification/). Combina com as fases 1 e 2.
