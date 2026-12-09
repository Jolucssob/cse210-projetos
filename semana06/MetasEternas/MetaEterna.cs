
using System;

public class MetaEterna : Meta
{
    // Construtor.
    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
    }

    // Registra o evento e retorna os pontos.
    public override int RegistrarEvento()
    {
        return ObterPontos();
    }

    // Uma meta eterna nunca e concluida.
    public override bool EstaCompleta()
    {
        return false;
    }

    // Prepara os dados para salvamento.
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaEterna:{ObterNome()},{ObterDescricao()},{ObterPontos()}";
    }
}
