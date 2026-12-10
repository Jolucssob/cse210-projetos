
using System;

public class Corrida : Atividade
{
    // Atributo privado.
    private double _distancia;

    // Construtor.
    public Corrida(DateTime data, int duracao, double distancia)
        : base(data, duracao)
    {
        _distancia = distancia;
    }

    // Retorna a distancia em quilometros.
    public override double ObterDistancia()
    {
        return _distancia;
    }

    // Calcula a velocidade em km/h.
    public override double ObterVelocidade()
    {
        return (_distancia / ObterDuracao()) * 60;
    }

    // Calcula o ritmo em minutos por quilometro.
    public override double ObterRitmo()
    {
        return ObterDuracao() / _distancia;
    }
}
