using System;
using System.Collections.Generic;

public class AtividadeListagem : Atividade
{
    private List<string> _mensagens = new List<string>()
    {
        "Quais são as pessoas que você aprecia?",
        "Quais são seus pontos fortes?",
        "Quais boas ações você realizou nesta semana?",
        "Quais são seus objetivos pessoais?",
        "Quais pessoas inspiram você?"
    };

    private Random _aleatorio = new Random();

    private int _quantidadeItens;

    public AtividadeListagem()
        : base(
            "Listagem",
            "Esta atividade ajudará você a refletir " +
            "sobre aspectos positivos da sua vida, " +
            "listando o maior número possível de itens."
        )
    {
        _quantidadeItens = 0;
    }

    private string SelecionarMensagem()
    {
        int indice = _aleatorio.Next(_mensagens.Count);

        return _mensagens[indice];
    }
    public void Executar()
    {
        ExibirMensagemInicial();

        _quantidadeItens = 0;

        Console.WriteLine("Liste suas respostas para a seguinte pergunta:");
        Console.WriteLine();

        Console.WriteLine(SelecionarMensagem());

        Console.WriteLine();
        Console.WriteLine("Prepare-se para começar:");

        ExibirContagemRegressiva(5);

        Console.WriteLine();
        Console.WriteLine("Digite suas respostas e pressione Enter.");

        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());

        string resposta = "";

        Console.Write("> ");

        while (DateTime.Now < fim)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(resposta))
                    {
                        _quantidadeItens++;
                    }

                    resposta = "";
                    Console.WriteLine();
                    Console.Write("> ");
                }
                else if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (resposta.Length > 0)
                    {
                        resposta = resposta.Substring(
                            0, resposta.Length - 1
                        );

                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    resposta += tecla.KeyChar;
                    Console.Write(tecla.KeyChar);
                }
            }

            Thread.Sleep(20);
        }

        Console.WriteLine();
        Console.WriteLine("Tempo encerrado!");

        Console.WriteLine(
            $"Você listou {_quantidadeItens} itens."
        );

        ExibirMensagemFinal();
    }
}