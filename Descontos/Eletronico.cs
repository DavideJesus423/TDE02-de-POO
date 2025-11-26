public class Eletronico : Produto
{
    public Eletronico(string nome, decimal preco) : base(nome, preco) { }

    public override decimal CalcularDesconto()
    {
        return Preco * 0.90m; // 10% de desconto
    }
}
