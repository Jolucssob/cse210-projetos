public class Atividade
{
    // Atributos privados
    private string _nome;
    private string _descricao;
    private int _duracao;

    // Construtor da classe base
    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
        _duracao = 0;
    }

    // Retorna a duração da atividade
    public int ObterDuracao()
    {
        return _duracao;
    }

    // Solicita e valida a duração da atividade
    public void SolicitarDuracao()
    {
        int segundos;

        Console.Write("Informe a duração em segundos: ");

        while (!int.TryParse(Console.ReadLine(), out segundos)
               || segundos <= 0)
        {
            Console.Write("Digite um número inteiro positivo: ");
        }

        _duracao = segundos;
    }
    // Exibe uma contagem regressiva
    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
    // Exibe uma animação durante a espera
    public void ExibirAnimacao(int segundos)
    {
        string[] simbolos = { "|", "/", "-", "\\" };

        DateTime fim = DateTime.Now.AddSeconds(segundos);

        int indice = 0;

        while (DateTime.Now < fim)
        {
            Console.Write(simbolos[indice]);

            Thread.Sleep(250);

            Console.Write("\b \b");

            indice = (indice + 1) % simbolos.Length;
        }
    }
    // Exibe a mensagem inicial da atividade
    public void ExibirMensagemInicial()
    {
        Console.Clear();

        Console.WriteLine($"Bem-vindo à atividade de {_nome}!");
        Console.WriteLine();

        Console.WriteLine(_descricao);
        Console.WriteLine();

        SolicitarDuracao();

        Console.Clear();

        Console.WriteLine("Prepare-se para começar...");

        ExibirAnimacao(3);

        Console.WriteLine();
    }
    // Exibe a mensagem de encerramento
    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Parabéns! Você fez um bom trabalho!");

        ExibirAnimacao(3);

        Console.WriteLine();

        Console.WriteLine(
            $"Você concluiu {_duracao} segundos da atividade de {_nome}."
        );

        ExibirAnimacao(3);

        Console.WriteLine();
    }
}