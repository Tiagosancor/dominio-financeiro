
namespace DominioFinanceiro
{
    public class ContaBancaria
    {
        private readonly int _numeroConta;
        private readonly string _titular;
        private decimal _saldo;
        private readonly IRelogio _relogio;

        public int NumeroConta => _numeroConta;
        public string Titular => _titular;
        public decimal Saldo => _saldo;

        private readonly List<Operacao> _operacoes = new();
        public IReadOnlyList<Operacao> Operacoes => _operacoes;

        public ContaBancaria(int numeroConta, string titular, decimal saldoInicial, IRelogio relogio)
        {
            if (numeroConta <= 0)
                throw new ArgumentException("O número da conta inválido, o número da mesma deve ser positivo.", nameof(numeroConta));
            if (string.IsNullOrWhiteSpace(titular))
                throw new ArgumentException("O nome do titular da conta é obrigatório.", nameof(titular));
            if (saldoInicial < 0)
                throw new ArgumentException("O saldo inicial não pode ser negativo.", nameof(saldoInicial));
            
            _relogio = relogio ?? throw new ArgumentNullException(nameof(relogio));
            _numeroConta = numeroConta;
            _titular = titular;
            _saldo = saldoInicial;
        }

        private void RegistrarOperação(TipoOperacao tipo, decimal valor, string descricao)
        {
            _operacoes.Add(new Operacao(_relogio.Agora, tipo, valor, descricao));
        }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do depósito deve ser positivo.", nameof(valor));

            _saldo += valor;

            RegistrarOperação(TipoOperacao.Deposito, valor, "Depósito realizado.");
        }

        public void Sacar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser maior que 0.", nameof(valor));
            if (valor > _saldo)
                throw new InvalidOperationException("Saldo insuficiente para realizar saque.");
            
            _saldo -= valor;

            RegistrarOperação(TipoOperacao.Saque, valor, "Saque realizado.");
        }

        private void CreditarTransferencia(decimal valor, int contaOrigem)
        {
            _saldo += valor;

            RegistrarOperação(TipoOperacao.TransferenciaRecebida, valor, $"Transferência recebida da conta {contaOrigem}");
        }

        public void Transferir(ContaBancaria destino, decimal valor)
        {
            if (destino is null)
                throw new ArgumentNullException(nameof(destino), "Conta de destino inválida.");
            if (ReferenceEquals(destino, this))
                throw new ArgumentException("A conta de destino não pode ser a mesma conta de origem.", nameof(destino));
            if (valor <= 0)
                throw new ArgumentException("O valor da transferência deve ser positivo.", nameof(valor));
            if (valor > _saldo)
                throw new InvalidOperationException("Saldo insuficiente para realizar transferência.");

            _saldo -= valor;

            RegistrarOperação(
                TipoOperacao.TransferenciaEnviada, 
                valor,
                $"Transferência enviada para a conta {destino.NumeroConta}");

            destino.CreditarTransferencia(valor, _numeroConta);
        }
    }
}
