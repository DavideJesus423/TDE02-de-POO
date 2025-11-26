public abstract class Produto : IDesconto
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    public Produto(string nome, decimal preco)
    {
        if (preco < 0)
            throw new ArgumentException("O preço não pode ser negativo.");

        Nome = nome;
        Preco = preco;
    }

    public abstract decimal CalcularDesconto();
}
