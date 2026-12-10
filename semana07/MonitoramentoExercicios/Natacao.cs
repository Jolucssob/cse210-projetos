
using System;

public class Natacao : Atividade
{
    // Atributo privado.
    private int _voltas;

    // Construtor.
    public Natacao(DateTime data, int duracao, int voltas)
        : base(data, duracao)
    {
        _voltas = voltas;
    }

    // Calcula a distancia em quilometros.
    public override double ObterDistancia()
    {
        return (_voltas * 50.0) / 1000;
    }

    // Calcula a velocidade em km/h.
    public override double ObterVelocidade()
    {
        return (ObterDistancia() / ObterDuracao()) * 60;
    }

    // Calcula o ritmo em minutos por quilometro.
    public override double ObterRitmo()
    {
        return ObterDuracao() / ObterDistancia();
    }
}
