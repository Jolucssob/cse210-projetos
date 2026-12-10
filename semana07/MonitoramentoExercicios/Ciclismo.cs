
using System;

public class Ciclismo : Atividade
{
    // Atributo privado.
    private double _velocidade;

    // Construtor.
    public Ciclismo(DateTime data, int duracao, double velocidade)
        : base(data, duracao)
    {
        _velocidade = velocidade;
    }

    // Calcula a distancia em quilometros.
    public override double ObterDistancia()
    {
        return (_velocidade * ObterDuracao()) / 60;
    }

    // Retorna a velocidade em km/h.
    public override double ObterVelocidade()
    {
        return _velocidade;
    }

    // Calcula o ritmo em minutos por quilometro.
    public override double ObterRitmo()
    {
        return 60 / _velocidade;
    }
}
