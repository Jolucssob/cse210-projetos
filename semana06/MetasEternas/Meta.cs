
using System;

public abstract class Meta
{
    // Atributos privados: encapsulamento.
    private string _nome;
    private string _descricao;
    private int _pontos;

    // Construtor da classe base.
    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    // Retorna o nome da meta.
    public string ObterNome()
    {
        return _nome;
    }

    // Retorna a descricao da meta.
    public string ObterDescricao()
    {
        return _descricao;
    }

    // Retorna os pontos da meta.
    public int ObterPontos()
    {
        return _pontos;
    }

    // Metodos abstratos: polimorfismo.
    public abstract int RegistrarEvento();

    public abstract bool EstaCompleta();

    // Metodo virtual com implementacao padrao.
    public virtual string ObterDetalhesTexto()
    {
        string status = EstaCompleta() ? "[X]" : "[ ]";

        return $"{status} {_nome} ({_descricao})";
    }

    // Representacao da meta para salvamento.
    public abstract string ObterRepresentacaoEmTexto();
}

