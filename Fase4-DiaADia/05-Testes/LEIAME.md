# Testes automáticos

Este você cria do zero. No terminal, dentro da pasta `Fase4-DiaADia/05-Testes`:

```bash
dotnet new xunit -o ContaTestes
```

Copie a classe `ContaBancaria` para dentro de `ContaTestes` e escreva 3 testes: depósito válido, saque válido e saque acima do saldo. Para rodar:

```bash
dotnet test ContaTestes
```
