
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Cria uma lista de atividades.
        List<Atividade> atividades = new List<Atividade>();

        // Cria os objetos das classes derivadas.
        Corrida corrida = new Corrida(
            new DateTime(2026, 12, 9), 30, 5.0);

        Ciclismo ciclismo = new Ciclismo(
            new DateTime(2026, 12, 9), 45, 20.0);

        Natacao natacao = new Natacao(
            new DateTime(2026, 12, 9), 40, 40);

        // Adiciona diferentes tipos de objetos
        // na mesma lista de atividades.
        atividades.Add(corrida);
        atividades.Add(ciclismo);
        atividades.Add(natacao);

        Console.WriteLine(
            "===== MONITORAMENTO DE EXERCICIOS =====");

        Console.WriteLine();

        // Demonstra o polimorfismo.
        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(atividade.ObterResumo());
            Console.WriteLine();
        }
    }
}
