public class Roupa : Produto
{
    public Roupa(string nome, decimal preco) : base(nome, preco) { }

    public override decimal CalcularDesconto()
    {
        return Preco * 0.85m; // 15% de desconto
    }
}
