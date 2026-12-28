namespace POO;

public class ContaBancaria
{
    public ContaBancaria(string titular, decimal saldoInicial = 0m)
    {
        if (string.IsNullOrWhiteSpace(titular))
        {
            throw new ArgumentException("O titular é obrigatório.", nameof(titular));
        }

        if (saldoInicial < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(saldoInicial), "O saldo inicial não pode ser negativo.");
        }

        Titular = titular;
        Saldo = saldoInicial;
    }

    public string Titular { get; }

    public decimal Saldo { get; private set; }

    public void Depositar(decimal valor)
    {
        if (valor <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(valor), "O valor do depósito deve ser positivo.");
        }

        Saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        if (valor <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(valor), "O valor do saque deve ser positivo.");
        }

        if (valor > Saldo)
        {
            throw new InvalidOperationException("Saldo insuficiente.");
        }

        Saldo -= valor;
    }
}
