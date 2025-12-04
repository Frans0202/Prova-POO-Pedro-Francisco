class ClientePJ : Cliente
    {
    public string cnpj;
    public string nomeFantasia;
    public string razãoSocial;

    public double valor;


    public override double DescontoEspecial(double _valor)
    {
        if (_valor > 500 && _valor < 1000)
        {
            _valor = 6;
        }
        else if (_valor > 1000)
        {
            _valor = 9;

        }
        valor = _valor;
        return valor;
    }
}

