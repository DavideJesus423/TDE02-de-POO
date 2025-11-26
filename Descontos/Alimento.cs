public class Alimento : Produto
{
    public Alimento(string nome, decimal preco) : base(nome, preco) { }

    public override decimal CalcularDesconto()
    {
        return Preco * 0.95m; // 5% de desconto
    }
}
