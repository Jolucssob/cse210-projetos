public class Tarefa
{
    // Atributos privados - Encapsulamento
    private string _nomeEstudante;
    private string _topico;

    // Construtor da classe base
    public Tarefa(string nomeEstudante, string topico)
    {
        _nomeEstudante = nomeEstudante;
        _topico = topico;
    }

    // Retorna o resumo da tarefa
    public string ObterResumo()
    {
        return $"{_nomeEstudante} - {_topico}";
    }

    // Retorna o nome do estudante
    public string ObterNomeEstudante()
    {
        return _nomeEstudante;
    }
}