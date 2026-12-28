// Transferência e extrato
//
// Parte 1: crie o método Transferir(ContaBancaria destino, decimal valor).
//   Ele só deposita no destino se o saque der certo, e devolve true ou false.
// Parte 2: guarde um histórico das operações e crie um método
//   que mostra o extrato.
//
// Teste: Ana tem 100 e transfere 40 para Bia: Ana fica com 60, Bia com 40.
// Transferir 500 devolve false e não muda nenhum saldo.

var ana = new ContaBancaria("Ana");
var bia = new ContaBancaria("Bia");
ana.Depositar(100);

// Teste seus métodos aqui:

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
