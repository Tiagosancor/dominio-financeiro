namespace DominioFinanceiro
{
    public record Operacao(
        DateTime Data,
        TipoOperacao Tipo,
        decimal Valor,
        string Descricao
    );
}
