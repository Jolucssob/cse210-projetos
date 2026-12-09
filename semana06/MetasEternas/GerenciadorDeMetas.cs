
using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorDeMetas
{
    // Atributos privados.
    private List<Meta> _metas;
    private int _pontuacao;

    // Construtor.
    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontuacao = 0;
    }

    // Exibe o perfil e a pontuacao do jogador.
    public void ExibirInformacoesDoJogador()
    {
        int nivel = ObterNivel();
        int pontosRestantes = 500 - (_pontuacao % 500);

        Console.WriteLine();
        Console.WriteLine("===== PERFIL DO JOGADOR =====");
        Console.WriteLine($"Pontuacao: {_pontuacao}");
        Console.WriteLine($"Nivel: {nivel}");
        Console.WriteLine($"Titulo: {ObterTitulo()}");
        Console.WriteLine($"Proximo nivel: faltam {pontosRestantes} pontos.");
        Console.WriteLine();
    }

    // Exibe o menu principal.
    public void ExibirMenu()
    {
        Console.WriteLine("===== METAS ETERNAS =====");
        Console.WriteLine();
        Console.WriteLine("1. Criar nova meta");
        Console.WriteLine("2. Listar metas");
        Console.WriteLine("3. Salvar metas");
        Console.WriteLine("4. Carregar metas");
        Console.WriteLine("5. Registrar evento");
        Console.WriteLine("6. Sair");
        Console.WriteLine();
        Console.Write("Selecione uma opcao: ");
    }

    // Lista os detalhes das metas.
    public void ListarDetalhesDasMetas()
    {
        Console.WriteLine();
        Console.WriteLine("===== SUAS METAS =====");

        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_metas[i].ObterDetalhesTexto()}");
        }
    }

    // Valida a entrada de numeros positivos.
    private int LerNumeroPositivo(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);

            if (int.TryParse(Console.ReadLine(), out int numero)
                && numero > 0)
            {
                return numero;
            }

            Console.WriteLine("Digite um numero inteiro positivo.");
        }
    }

    // Cria uma nova meta.
    public void CriarMeta()
    {
        Console.WriteLine();
        Console.WriteLine("Tipos de metas:");
        Console.WriteLine("1. Meta simples");
        Console.WriteLine("2. Meta eterna");
        Console.WriteLine("3. Meta de lista de tarefas");

        Console.Write("Qual tipo de meta deseja criar? ");
        string opcao = Console.ReadLine() ?? "";

        if (opcao != "1" && opcao != "2" && opcao != "3")
        {
            Console.WriteLine("Opcao invalida.");
            return;
        }

        Console.Write("Qual e o nome da meta? ");
        string nome = Console.ReadLine() ?? "";

        Console.Write("Qual e a descricao da meta? ");
        string descricao = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(descricao) ||
            nome.Contains(',') || descricao.Contains(',') ||
            nome.Contains(':') || descricao.Contains(':'))
        {
            Console.WriteLine(
                "Informe textos validos, sem virgulas ou dois-pontos.");
            return;
        }

        int pontos = LerNumeroPositivo(
            "Quantos pontos vale esta meta? ");

        switch (opcao)
        {
            case "1":
                _metas.Add(new MetaSimples(
                    nome, descricao, pontos));
                break;

            case "2":
                _metas.Add(new MetaEterna(
                    nome, descricao, pontos));
                break;

            case "3":
                int quantidade = LerNumeroPositivo(
                    "Quantas vezes deseja realizar esta meta? ");

                int bonus = LerNumeroPositivo(
                    "Qual sera o bonus pela conclusao? ");

                _metas.Add(new MetaDeListaDeTarefas(
                    nome, descricao, pontos, quantidade, bonus));
                break;
        }

        Console.WriteLine("Meta criada com sucesso!");
    }

    // Registra eventos e verifica a promocao de nivel.
    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        ListarDetalhesDasMetas();

        int numero = LerNumeroPositivo(
            "Qual meta voce realizou? ");

        if (numero > _metas.Count)
        {
            Console.WriteLine("Meta inexistente.");
            return;
        }

        Meta metaSelecionada = _metas[numero - 1];

        int nivelAnterior = ObterNivel();

        int pontosGanhos = metaSelecionada.RegistrarEvento();

        if (pontosGanhos == 0)
        {
            Console.WriteLine("Esta meta ja foi concluida.");
            return;
        }

        _pontuacao += pontosGanhos;

        Console.WriteLine();
        Console.WriteLine(
            $"Parabens! Voce ganhou {pontosGanhos} pontos!");
        Console.WriteLine($"Pontuacao total: {_pontuacao}");

        int novoNivel = ObterNivel();

        if (novoNivel > nivelAnterior)
        {
            Console.WriteLine();
            Console.WriteLine("********************************");
            Console.WriteLine("PARABENS! VOCE SUBIU DE NIVEL!");
            Console.WriteLine($"Novo nivel: {novoNivel}");
            Console.WriteLine($"Novo titulo: {ObterTitulo()}");
            Console.WriteLine("********************************");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para continuar.");
        Console.ReadLine();
    }

    // Salva as metas e a pontuacao em um arquivo.
    public void SalvarMetas()
    {
        Console.Write("Informe o nome do arquivo: ");
        string nomeArquivo = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nomeArquivo))
        {
            Console.WriteLine("Nome de arquivo invalido.");
            return;
        }

        try
        {
            using (StreamWriter arquivo = new StreamWriter(nomeArquivo))
            {
                // Salva a pontuacao na primeira linha.
                arquivo.WriteLine(_pontuacao);

                // Salva todas as metas.
                foreach (Meta meta in _metas)
                {
                    arquivo.WriteLine(
                        meta.ObterRepresentacaoEmTexto());
                }
            }

            Console.WriteLine("Metas salvas com sucesso!");
        }
        catch (Exception erro)
        {
            Console.WriteLine($"Erro ao salvar: {erro.Message}");
        }
    }

    // Recupera as metas e a pontuacao salvas.
    public void CarregarMetas()
    {
        Console.Write("Informe o nome do arquivo: ");
        string nomeArquivo = Console.ReadLine() ?? "";

        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo nao encontrado.");
            return;
        }

        try
        {
            string[] linhas = File.ReadAllLines(nomeArquivo);

            if (linhas.Length == 0)
            {
                Console.WriteLine("O arquivo esta vazio.");
                return;
            }

            int pontuacaoCarregada = int.Parse(linhas[0]);

            List<Meta> metasCarregadas = new List<Meta>();

            for (int i = 1; i < linhas.Length; i++)
            {
                string[] partes = linhas[i].Split(':', 2);

                string tipo = partes[0];
                string[] dados = partes[1].Split(',');

                string nome = dados[0];
                string descricao = dados[1];
                int pontos = int.Parse(dados[2]);

                switch (tipo)
                {
                    case "MetaSimples":

                        bool completada = bool.Parse(dados[3]);

                        metasCarregadas.Add(
                            new MetaSimples(
                                nome,
                                descricao,
                                pontos,
                                completada));

                        break;

                    case "MetaEterna":

                        metasCarregadas.Add(
                            new MetaEterna(
                                nome,
                                descricao,
                                pontos));

                        break;

                    case "MetaDeListaDeTarefas":

                        int quantidade = int.Parse(dados[3]);
                        int bonus = int.Parse(dados[4]);
                        int concluida = int.Parse(dados[5]);

                        metasCarregadas.Add(
                            new MetaDeListaDeTarefas(
                                nome,
                                descricao,
                                pontos,
                                quantidade,
                                bonus,
                                concluida));

                        break;

                    default:

                        throw new FormatException(
                            "Tipo de meta desconhecido.");
                }
            }

            // Atualiza os dados somente apos a leitura completa.
            _pontuacao = pontuacaoCarregada;
            _metas = metasCarregadas;

            Console.WriteLine("Metas carregadas com sucesso!");
            Console.WriteLine(
                $"Pontuacao recuperada: {_pontuacao}");
        }
        catch (Exception erro)
        {
            Console.WriteLine($"Erro ao carregar: {erro.Message}");
        }
    }

    // Controla a execucao do programa.
    public void Iniciar()
    {
        bool executando = true;

        while (executando)
        {
            ExibirInformacoesDoJogador();
            ExibirEstatisticas();
            ExibirMenu();

            string opcao = Console.ReadLine() ?? "";

            switch (opcao)
            {
                case "1":
                    CriarMeta();
                    break;

                case "2":
                    ListarDetalhesDasMetas();

                    Console.WriteLine();
                    Console.WriteLine(
                        "Pressione ENTER para retornar ao menu.");
                    Console.ReadLine();

                    break;

                case "3":
                    SalvarMetas();
                    break;

                case "4":
                    CarregarMetas();
                    break;

                case "5":
                    RegistrarEvento();
                    break;

                case "6":
                    executando = false;

                    Console.WriteLine();
                    Console.WriteLine(
                        "Obrigado por utilizar o Programa de Metas Eternas!");
                    Console.WriteLine(
                        "Continue trabalhando em suas metas!");

                    break;

                default:
                    Console.WriteLine(
                        "Opcao invalida. Tente novamente.");
                    break;
            }
        }
    }

    // Criatividade: estatisticas das metas.
    private void ExibirEstatisticas()
    {
        int total = _metas.Count;
        int concluidas = 0;

        foreach (Meta meta in _metas)
        {
            if (meta.EstaCompleta())
            {
                concluidas++;
            }
        }

        int pendentes = total - concluidas;

        Console.WriteLine("===== ESTATISTICAS =====");
        Console.WriteLine($"Total de metas: {total}");
        Console.WriteLine($"Metas concluidas: {concluidas}");
        Console.WriteLine($"Metas nao concluidas: {pendentes}");
        Console.WriteLine();
    }

    // Criatividade: sistema de niveis.
    // O jogador sobe de nivel a cada 500 pontos.
    private int ObterNivel()
    {
        return (_pontuacao / 500) + 1;
    }

    // Criatividade: titulos de conquista.
    private string ObterTitulo()
    {
        int nivel = ObterNivel();

        switch (nivel)
        {
            case 1:
                return "Iniciante";

            case 2:
                return "Aprendiz";

            case 3:
                return "Explorador";

            case 4:
                return "Conquistador";

            default:
                return "Mestre das Metas";
        }
    }
}
