public class TarefaDeMatematica : Tarefa
{
    // Atributos específicos da classe derivada
    private string _capitulo;
    private string _problemas;

    // Construtor da classe derivada
    public TarefaDeMatematica(
        string nomeEstudante,
        string topico,
        string capitulo,
        string problemas
    ) : base(nomeEstudante, topico)
    {
        _capitulo = capitulo;
        _problemas = problemas;
    }

    // Retorna a lista de tarefas de matemática
    public string ObterListaDeTarefas()
    {
        return $"Capítulo {_capitulo} Problemas {_problemas}";
    }
}