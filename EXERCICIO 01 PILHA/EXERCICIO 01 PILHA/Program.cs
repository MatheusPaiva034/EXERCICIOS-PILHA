 {
      
        Stack<string> historico = new Stack<string>();

       
        Stack<string> avancar = new Stack<string>();

        string paginaAtual = "Página Inicial";

        int opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("=== SIMULADOR DE NAVEGADOR ===");
            Console.WriteLine("Página atual: " + paginaAtual);
            Console.WriteLine();

            Console.WriteLine("1 - Visitar nova URL");
            Console.WriteLine("2 - Voltar");
            Console.WriteLine("3 - Avançar");
            Console.WriteLine("4 - Exibir página atual");
            Console.WriteLine("0 - Sair");

            Console.Write("\nEscolha: ");
            opcao = int.Parse(Console.ReadLine());

            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    
                    historico.Push(paginaAtual);

                    Console.Write("Digite a nova URL: ");
                    paginaAtual = Console.ReadLine();

                   
                    avancar.Clear();

                    Console.WriteLine("Nova página visitada!");
                    break;

                case 2:
                    
                    if (historico.Count > 0)
                    {
                       
                        avancar.Push(paginaAtual);

                        
                        paginaAtual = historico.Pop();

                        Console.WriteLine("Voltou para: " + paginaAtual);
                    }
                    else
                    {
                        Console.WriteLine("Não há páginas anteriores.");
                    }
                    break;

                case 3:
                    
                    if (avancar.Count > 0)
                    {
                        
                        historico.Push(paginaAtual);

                       
                        paginaAtual = avancar.Pop();

                        Console.WriteLine("Avançou para: " + paginaAtual);
                    }
                    else
                    {
                        Console.WriteLine("Não há páginas para avançar.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Página atual: " + paginaAtual);
                    break;

                case 0:
                    Console.WriteLine("Encerrando...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

        } while (opcao != 0);
    }
