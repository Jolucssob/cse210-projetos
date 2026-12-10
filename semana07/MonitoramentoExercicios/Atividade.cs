
using System;

public abstract class Atividade
{
    // Atributos privados.
    private DateTime _data;
    private int _duracao;

    // Construtor.
    public Atividade(DateTime data, int duracao)
    {
        _data = data;
        _duracao = duracao;
    }

    // Retorna a data da atividade.
    public DateTime ObterData()
    {
        return _data;
    }

    // Retorna a duracao em minutos.
    public int ObterDuracao()
    {
        return _duracao;
    }

    // Metodos abstratos.
    public abstract double ObterDistancia();

    public abstract double ObterVelocidade();

    public abstract double ObterRitmo();

    // Produz o resumo da atividade.
    public string ObterResumo()
    {
        return $"{_data:dd MMM yyyy} " +
               $"{GetType().Name} ({_duracao} min) - " +
               $"Distancia: {ObterDistancia():F2} km, " +
               $"Velocidade: {ObterVelocidade():F2} km/h, " +
               $"Ritmo: {ObterRitmo():F2} min/km";
    }
}
