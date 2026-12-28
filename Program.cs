using POO;

var conta = new ContaBancaria("Jadson", 500m);

conta.Depositar(250m);
conta.Sacar(100m);

Console.WriteLine($"Titular: {conta.Titular}");
Console.WriteLine($"Saldo: {conta.Saldo:C}");
