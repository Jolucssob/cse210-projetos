
using System;

public class MetaDeListaDeTarefas : Meta
{
    // Atributos privados.
    private int _quantidadeConcluida;
    private int _quantidadeNecessaria;
    private int _bonus;

    // Construtor.
    public MetaDeListaDeTarefas(
        string nome,
        string descricao,
        int pontos,
        int quantidadeNecessaria,
        int bonus,
        int quantidadeConcluida = 0)
        : base(nome, descricao, pontos)
    {
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
        _quantidadeConcluida = quantidadeConcluida;
    }

    // Registra um evento.
    public override int RegistrarEvento()
    {
        if (EstaCompleta())
        {
            return 0;
        }

        _quantidadeConcluida++;

        if (EstaCompleta())
        {
            return ObterPontos() + _bonus;
        }

        return ObterPontos();
    }

    // Verifica se a meta foi concluida.
    public override bool EstaCompleta()
    {
        return _quantidadeConcluida >= _quantidadeNecessaria;
    }

    // Exibe os detalhes e o progresso.
    public override string ObterDetalhesTexto()
    {
        return $"{base.ObterDetalhesTexto()} -- Concluida {_quantidadeConcluida}/{_quantidadeNecessaria} vezes";
    }

    // Prepara os dados para salvamento.
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaDeListaDeTarefas:{ObterNome()},{ObterDescricao()},{ObterPontos()},{_quantidadeNecessaria},{_bonus},{_quantidadeConcluida}";
    }
}
