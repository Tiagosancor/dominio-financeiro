using System.Linq;

namespace DominioFinanceiro
{
    public class Banco
    {
        private readonly List<ContaBancaria> _contas = new();
        private readonly IRelogio _relogio;

        public IReadOnlyList<ContaBancaria> Contas => _contas;

        public Banco(IRelogio relogio)
        {
            _relogio = relogio ?? throw new ArgumentNullException(nameof(relogio));
        }

        public ContaBancaria CriarConta(int numeroConta, string titular, decimal saldoInicial)
        {
            if (_contas.Any(c => c.NumeroConta == numeroConta))
                throw new InvalidOperationException("Já existe uma conta com esse número.");

            var conta = new ContaBancaria(numeroConta, titular, saldoInicial, _relogio);
            _contas.Add(conta);
            return conta;
        }

        public ContaBancaria? BuscarConta(int numeroConta)
        {
            return _contas.FirstOrDefault(c => c.NumeroConta == numeroConta);
        }

        public void Transferir(int numeroOrigem, int numeroDestino, decimal valor)
        {
            var origem = BuscarConta(numeroOrigem)
                ?? throw new InvalidOperationException("Conta de origem não encontrada.");

            var destino = BuscarConta(numeroDestino)
                ?? throw new InvalidOperationException("Conta de destino não encontrada.");

            origem.Transferir(destino, valor);
        }
    }
}
