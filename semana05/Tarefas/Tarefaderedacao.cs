public class TarefaDeRedacao : Tarefa
{
    // Atributo privado da classe derivada
    private string _titulo;

    // Construtor
    public TarefaDeRedacao(
        string nomeEstudante,
        string topico,
        string titulo
    ) : base(nomeEstudante, topico)
    {
        _titulo = titulo;
    }

    // Retorna as informações da redação
    public string ObterInformacoesDaRedacao()
    {
        return $"{_titulo} por {ObterNomeEstudante()}";
    }
}