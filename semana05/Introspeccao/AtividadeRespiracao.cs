public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao()
        : base(
            "Respiração",
            "Esta atividade ajudará você a relaxar, " +
            "inspirando e expirando lentamente. " +
            "Concentre-se na sua respiração."
        )
    {
    }
    // Executa a atividade de respiração
    public void Executar()
    {
        ExibirMensagemInicial();

        int tempoRestante = ObterDuracao();

        while (tempoRestante > 0)
        {
            Console.Write("\nInspire naturalmente... ");

            int pausa = Math.Min(3, tempoRestante);

            ExibirContagemRegressiva(pausa);

            tempoRestante -= pausa;

            if (tempoRestante > 0)
            {
                Console.Write("\nExpire naturalmente... ");

                pausa = Math.Min(3, tempoRestante);

                ExibirContagemRegressiva(pausa);

                tempoRestante -= pausa;
            }

            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}