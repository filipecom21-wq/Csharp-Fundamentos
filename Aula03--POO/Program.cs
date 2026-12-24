
var pedidoPix = new Pedido(100m, new PagamentoPix());
pedidoPix.Finalizar();

var pedidoCartao = new Pedido(250m, new PagamentoCartao());
pedidoCartao.Finalizar();
public interface IPagamento
{
    public void Pagar(decimal valor);
}

public class PagamentoPix : IPagamento
{

    public void Pagar(decimal valor)
    {
        Console.WriteLine($"Pagamento realizado por pix no valor de {valor} reais.");
    }
}

public class PagamentoCartao : IPagamento
{

    public void Pagar(decimal valor)
    {
        Console.WriteLine($"Pagamento realizado por cartão no valor de {valor} reais.");
    }
}

public class Pedido
{
    public decimal ValorTotal { get; private set; }
    public bool Pago { get; private set; }

    private readonly IPagamento _pagamento;

    public Pedido(decimal valorTotal, IPagamento pagamento)
    {
        if(valorTotal <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(valorTotal),
                "Valor inválido."
            );
        }

        ValorTotal = valorTotal;
        _pagamento = pagamento;
        Pago = false;
    }

    public void Finalizar()
    {
        if(Pago == true)
        {
            throw new InvalidOperationException(
                "O valor já foi pago."
            );
        }

        _pagamento.Pagar(ValorTotal);
        Pago = true;
    }
}
