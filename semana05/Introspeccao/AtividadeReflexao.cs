using System;
using System.Collections.Generic;

public class AtividadeReflexao : Atividade
{
    private List<string> _mensagens = new List<string>()
    {
        "Pense em uma ocasião em que você ajudou alguém.",
        "Pense em um desafio que conseguiu superar.",
        "Pense em uma ocasião em que aprendeu algo importante.",
        "Pense em uma boa ação que realizou."
    };

    private List<string> _perguntas = new List<string>()
    {
        "Por que essa experiência foi importante?",
        "Como você se sentiu?",
        "O que você aprendeu?",
        "Como você conseguiu superar o desafio?",
        "Como esse aprendizado pode ajudar no futuro?",
        "O que você faria novamente?"
    };

    public AtividadeReflexao()
        : base(
            "Reflexão",
            "Esta atividade ajudará você a refletir " +
            "sobre suas experiências e aprendizados."
        )
    {
    }
    private Random _aleatorio = new Random();

    private List<string> _perguntasDisponiveis =
        new List<string>();
    private string SelecionarMensagem()
    {
        int indice = _aleatorio.Next(_mensagens.Count);

        return _mensagens[indice];
    }
    private string SelecionarPergunta()
    {
        if (_perguntasDisponiveis.Count == 0)
        {
            _perguntasDisponiveis.AddRange(_perguntas);
        }

        int indice = _aleatorio.Next(
            _perguntasDisponiveis.Count
        );

        string pergunta = _perguntasDisponiveis[indice];

        _perguntasDisponiveis.RemoveAt(indice);

        return pergunta;
    }
    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine("Reflita sobre a seguinte experiência:");
        Console.WriteLine();

        Console.WriteLine(SelecionarMensagem());

        Console.WriteLine();
        Console.WriteLine("Pressione Enter quando estiver pronto.");
        Console.ReadLine();

        Console.WriteLine("Prepare-se para refletir...");
        ExibirContagemRegressiva(5);

        Console.Clear();

        int tempoRestante = ObterDuracao();

        while (tempoRestante > 0)
        {
            Console.WriteLine(SelecionarPergunta());

            int pausa = Math.Min(5, tempoRestante);

            ExibirAnimacao(pausa);

            tempoRestante -= pausa;

            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}