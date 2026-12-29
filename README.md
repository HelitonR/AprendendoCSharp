# Aprendendo C#

Roteiro de estudo de C# com exemplos e exercícios, do primeiro `Console.WriteLine` até um projeto próprio. São cinco fases, cerca de 10 semanas com 5 a 6 horas por semana.

Foi pensado para quem já programa em PHP e traz uma comparação entre as duas linguagens, mas serve para quem vem de outra.

## O que você vai fazer

| Fase | O que você aprende | Semanas | Projeto da fase |
| --- | --- | --- | --- |
| [1. Fundamentos](Fase1-Fundamentos) | Variáveis, condições, repetições | 1 | Jogo de adivinhar o número |
| [2. Organizar o código](Fase2-OrganizarCodigo) | Métodos, listas, dicionários, erros | 2 a 3 | Lista de tarefas no terminal |
| [3. Orientação a objetos](Fase3-Objetos) | Classes, interfaces, encapsulamento | 4 a 6 | Sistema de biblioteca |
| [4. C# do dia a dia](Fase4-DiaADia) | LINQ, arquivos JSON, async, testes | 7 a 8 | Controle de gastos que salva os dados |
| 5. Seu caminho | Web, jogos, desktop ou celular | 9 a 10 | Um projeto seu, criado do zero |

As explicações de cada fase estão no [Roteiro.md](Roteiro.md), também em [PDF](Roteiro.pdf).

## Como começar

Você precisa do [SDK do .NET](https://dotnet.microsoft.com/pt-br/download) 10 ou mais novo e de um editor, como o VS Code com a extensão [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit).

```bash
git clone https://github.com/HelitonR/AprendendoCSharp.git
cd AprendendoCSharp
dotnet run --project Fase1-Fundamentos/00-Exemplo
```

Para rodar outro exercício, troque o caminho.

## Como estudar

1. Leia a seção da fase no [Roteiro.md](Roteiro.md).
2. Rode o `00-Exemplo` da pasta e mude algo nele.
3. Faça os exercícios na ordem dos números. O enunciado está no topo de cada `Program.cs`.
4. Termine com o projeto da fase. Quando conseguir fazê-lo sem olhar a resposta, passe para a próxima.

Os exercícios vêm sem solução. O roteiro traz algumas, para você conferir depois de tentar.

## Diário de progresso

O [Progresso.md](Progresso.md) guarda onde você parou, as dúvidas de cada exercício e o que aprendeu. Ele vem em branco, com um modelo para preencher.

## Estudar com o Claude (opcional)

O repositório já vem configurado para o [Claude Code](https://claude.com/claude-code) agir como tutor: ele dá dicas e explica o porquê, sem entregar a solução, a não ser que você peça. Abra o Claude Code nesta pasta e avise quando terminar um exercício. Ele confere e, se estiver certo, registra no diário.
