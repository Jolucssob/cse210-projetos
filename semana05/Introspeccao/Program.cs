using System;

class Program
{
    static void Main(string[] args)
    {
        // Funcionalidades adicionais de criatividade:
        // 1. Sorteio de perguntas sem repetição
        //    até que todas tenham sido utilizadas.
        // 2. Estatísticas das atividades realizadas
        //    durante a sessão do programa.
        // 3. Validação da duração e das opções do menu.
        // 4. Encerramento automático da listagem.

        AtividadeRespiracao respiracao =
            new AtividadeRespiracao();

        AtividadeReflexao reflexao =
            new AtividadeReflexao();

        AtividadeListagem listagem =
            new AtividadeListagem();

        int totalRespiracao = 0;
        int totalReflexao = 0;
        int totalListagem = 0;

        string opcao = "";

        while (opcao != "5")
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("    PROGRAMA DE INTROSPECÇÃO");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("1. Atividade de Respiração");
            Console.WriteLine("2. Atividade de Reflexão");
            Console.WriteLine("3. Atividade de Listagem");
            Console.WriteLine("4. Estatísticas da sessão");
            Console.WriteLine("5. Sair");

            Console.WriteLine();
            Console.Write("Escolha uma opção: ");

            opcao = Console.ReadLine() ?? "";

            switch (opcao)
            {
                case "1":
                    respiracao.Executar();
                    totalRespiracao++;
                    break;

                case "2":
                    reflexao.Executar();
                    totalReflexao++;
                    break;

                case "3":
                    listagem.Executar();
                    totalListagem++;
                    break;

                case "4":
                    Console.Clear();

                    Console.WriteLine("================================");
                    Console.WriteLine("          ESTATÍSTICAS");
                    Console.WriteLine("================================");
                    Console.WriteLine();

                    Console.WriteLine(
                        $"Respiração: {totalRespiracao}"
                    );

                    Console.WriteLine(
                        $"Reflexão: {totalReflexao}"
                    );

                    Console.WriteLine(
                        $"Listagem: {totalListagem}"
                    );

                    int total = totalRespiracao
                        + totalReflexao
                        + totalListagem;

                    Console.WriteLine();
                    Console.WriteLine(
                        $"Total de atividades: {total}"
                    );

                    Console.WriteLine();
                    Console.WriteLine(
                        "Pressione Enter para retornar."
                    );

                    Console.ReadLine();
                    break;

                case "5":
                    Console.WriteLine();
                    Console.WriteLine(
                        "Obrigado por utilizar o programa!"
                    );
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    Console.WriteLine(
                        "Pressione Enter para continuar."
                    );

                    Console.ReadLine();
                    break;
            }
        }
    }
}