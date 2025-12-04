class ClientePF : Cliente
    {
    public string cpf;
    public DateOnly dataNas;
    public string nome;

    public double valor;

    public override double DescontoEspecial(double _valor)
    {
        if (_valor > 500 && _valor < 1000)
        {
            _valor = 5;
        }
        else if (_valor > 1000)
        {
            _valor = 7;

        }
        valor = _valor;
        return valor;
    }
}

