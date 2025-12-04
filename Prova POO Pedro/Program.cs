
ClientePF cpf = new ClientePF();
cpf.telefone = "(69) 99293-5393";
cpf.dataCadastro = "22/09/1989";
cpf.cpf = "023.589.756-75";

Servico s = new Servico();
s.descricao = "Troca de óleo";
s.valorSugerido = 180.00;
s.tempoEstimado = "30 minutos";


OrdemServico os = new OrdemServico();
os.dataInicio = "03/12/2025";
os.status = "Aberto";
os.porcentagemDesconto = 2;
os.cliente = cpf;


ItemServico its = new ItemServico();
its.valorUnitario = 180.00;
its.setQuantindade(2);
its.ordemServico = os;
its.servico = s;






