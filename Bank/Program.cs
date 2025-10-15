using Bank;

var banco = new BankInfo("Banco Orc", 123);
var agencia = new Agency(1001, "27300-000", "(24)99999-9999", banco);
var cliente = new Customer("Gorbag", "(24)98888-7777", 120);
var conta = new BankAccount(cliente, agencia, 50);

Console.WriteLine($"Cliente: {cliente.Name}, Idade (romana): {cliente.GetAgeInRoman()}");
Console.WriteLine($"Banco: {agencia.Bank.Name}, Agência: {agencia.Number}");
Console.WriteLine($"Saldo inicial: R${conta.Balance}");

conta.Saque(20);
Console.WriteLine($"Saldo após saque: R${conta.Balance}");
