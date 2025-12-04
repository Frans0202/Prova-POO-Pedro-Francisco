class OrdemServico : ItemServico
    {
       public int id;
       public string dataInicio;
       public string status;
       public double porcentagemDesconto;
       public double valorFinalOrdem;
       public Veiculo veiculo;
       public Cliente cliente;
       

public double CalculoValorFinal()
    {

        List<ItemServico> listaItens = new List<ItemServico>();
        foreach (ItemServico i in listaItens)
        {
            valorFinalOrdem += i.valorUnitario * getQuantidade();
        }

        valorFinalOrdem = valorFinalOrdem / (porcentagemDesconto / 100);
      //valorFinalOrdem = valorFinalOrdem * cliente.valor;
        return valorFinalOrdem;
    }

    public OrdemServico()
    {
        List<ItemServico> listaItens = new List<ItemServico>();
        CalculoValorFinal();
    }
}

