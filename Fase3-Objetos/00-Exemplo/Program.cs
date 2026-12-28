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
