abstract class Cliente
    {
    public int id;
    public string telefone;
    public string email;
    public string dataCadastro;

    public double valor;


    public virtual double DescontoEspecial(double _valor)
    {
        valor = _valor/100;
        return valor;
    }

}

