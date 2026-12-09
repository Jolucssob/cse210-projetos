
using System;

public class MetaSimples : Meta
{
    // Atributo privado.
    private bool _estaCompletada;

    // Construtor.
    public MetaSimples(string nome, string descricao, int pontos,
        bool estaCompletada = false)
        : base(nome, descricao, pontos)
    {
        _estaCompletada = estaCompletada;
    }

    // Registra a conclusao da meta.
    public override int RegistrarEvento()
    {
        if (_estaCompletada)
        {
            return 0;
        }

        _estaCompletada = true;

        return ObterPontos();
    }

    // Verifica se a meta foi concluida.
    public override bool EstaCompleta()
    {
        return _estaCompletada;
    }

    // Prepara os dados para salvamento.
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaSimples:{ObterNome()},{ObterDescricao()},{ObterPontos()},{_estaCompletada}";
    }
}

