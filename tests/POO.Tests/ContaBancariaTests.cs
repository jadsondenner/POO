using POO;

namespace POO.Tests;

public class ContaBancariaTests
{
    [Fact]
    public void Depositar_Deve_Aumentar_O_Saldo()
    {
        var conta = new ContaBancaria("Ana", 100m);

        conta.Depositar(50m);

        Assert.Equal(150m, conta.Saldo);
    }

    [Fact]
    public void Sacar_Com_Saldo_Suficiente_Deve_Reduzir_O_Saldo()
    {
        var conta = new ContaBancaria("Ana", 100m);

        conta.Sacar(30m);

        Assert.Equal(70m, conta.Saldo);
    }

    [Fact]
    public void Sacar_Sem_Saldo_Suficiente_Deve_Lancar_Exception()
    {
        var conta = new ContaBancaria("Ana", 100m);

        Assert.Throws<InvalidOperationException>(() => conta.Sacar(101m));
    }
}
