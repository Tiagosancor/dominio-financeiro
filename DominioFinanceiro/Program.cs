using DominioFinanceiro;

var banco = new Banco();

var contaA = banco.CriarConta(101112, "Francisco Coco", 1000);
var contaB = banco.CriarConta(202122, "Mauricio Matar", 500);

Console.WriteLine($"Saldo disponível na Conta {contaA.NumeroConta} é de {contaA.Saldo} reais.");
Console.WriteLine($"Saldo disponível na Conta {contaB.NumeroConta} é de {contaB.Saldo} reais.");

Console.WriteLine("\n=== Transferência válida ===");

banco.Transferir(101112, 202122, 250);

Console.WriteLine($"Saldo A {contaA.Saldo} reais.");
Console.WriteLine($"Saldo B {contaB.Saldo} reais.");

Console.WriteLine("\n=== Histórico Conta A ===");
foreach (var op in contaA.Operacoes)
    Console.WriteLine($"{op.Data:HH:mm:ss} | {op.Tipo} | {op.Valor} | {op.Descricao}");

Console.WriteLine("\n=== Histórico Conta B ===");
foreach (var op in contaB.Operacoes)
    Console.WriteLine($"{op.Data:HH:mm:ss} | {op.Tipo} | {op.Valor} | {op.Descricao}");

Console.WriteLine();
Console.WriteLine("=== Teste de erro proposital ===");

try
{
    banco.Transferir(101112, 202122, 2000);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Erro: {ex.Message}");
}

try
{
    banco.Transferir(101114, 202122, 500);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Erro: {ex.Message}");
}
