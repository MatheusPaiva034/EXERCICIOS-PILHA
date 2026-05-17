        Stack<int> operandos = new Stack<int>();
        Stack<char> operadores = new Stack<char>();

        Console.Write("Digite a expressão: ");
        string expressao = Console.ReadLine();

        // Divide a expressão pelos espaços
        string[] tokens = expressao.Split(' ');

        foreach (string token in tokens)
        {
            // Se for número
            if (int.TryParse(token, out int numero))
            {
                operandos.Push(numero);
            }
            else
            {
                char operadorAtual = token[0];

                // Verifica precedência
                while (operadores.Count > 0 &&
                       Precedencia(operadores.Peek()) >= Precedencia(operadorAtual))
                {
                    Calcular(operandos, operadores);
                }

                operadores.Push(operadorAtual);
            }
        }

        // Resolve operadores restantes
        while (operadores.Count > 0)
        {
            Calcular(operandos, operadores);
        }

        Console.WriteLine("\nResultado: " + operandos.Pop());
    

    // Método para verificar precedência
    static int Precedencia(char operador)
    {
        if (operador == '*' || operador == '/')
        {
            return 2;
        }

        if (operador == '+' || operador == '-')
        {
            return 1;
        }

        return 0;
    }

    // Método que realiza os cálculos
    static void Calcular(Stack<int> operandos, Stack<char> operadores)
    {
        int b = operandos.Pop();
        int a = operandos.Pop();

        char operador = operadores.Pop();

        int resultado = 0;

        switch (operador)
        {
            case '+':
                resultado = a + b;
                break;

            case '-':
                resultado = a - b;
                break;

            case '*':
                resultado = a * b;
                break;

            case '/':
                resultado = a / b;
                break;
        }

        operandos.Push(resultado);
    }