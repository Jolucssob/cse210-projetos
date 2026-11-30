using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== PROGRAMA DE TAREFAS ===");
        Console.WriteLine();

        // Teste da classe base Tarefa
        Tarefa tarefa1 = new Tarefa(
            "Samuel Silva",
            "Multiplicação"
        );

        Console.WriteLine(tarefa1.ObterResumo());
        Console.WriteLine();

        // Teste da classe derivada de Matemática
        TarefaDeMatematica tarefa2 = new TarefaDeMatematica(
            "Roberto Rodriguez",
            "Frações",
            "7.3",
            "8-19"
        );

        Console.WriteLine(tarefa2.ObterResumo());
        Console.WriteLine(tarefa2.ObterListaDeTarefas());
        Console.WriteLine();

        // Teste da classe derivada de Redação
        TarefaDeRedacao tarefa3 = new TarefaDeRedacao(
            "Mary Waters",
            "História Europeia",
            "As causas da Segunda Guerra Mundial"
        );

        Console.WriteLine(tarefa3.ObterResumo());
        Console.WriteLine(
            tarefa3.ObterInformacoesDaRedacao()
        );
    }
}