class ItemServico
    {
    public int id;
    public double valorUnitario;
    private int quantidade;
    public Servico servico;
    public OrdemServico ordemServico;


    public void setQuantindade(int _quantidade)
    {
        if (_quantidade <= 0)
        {
            throw new Exception("Valor de 'quantidade' menor ou igual a zero");
        }
        quantidade = _quantidade;
    }

    public int getQuantidade()
    {
        return quantidade;
    }






}

