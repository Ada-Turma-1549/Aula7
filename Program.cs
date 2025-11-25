namespace Aula7_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // FOR
            // WHILE
            // DO WHILE
            // FOREACH

            var nomes = new List<string>();

            nomes.Add("Mario");         // 0 -> PRIMEIRO 1 (Elemento número 1)
            nomes.Add("Joel");          // 1
            nomes.Add("Arabelle");      // 2
            nomes.Add("Renata");        // 3
            nomes.Add("Adriano");       // 4
            nomes.Add("Rafael");        // 5
            nomes.Add("João Paulo");    // 6
            nomes.Add("Fernando");      // 7 
            nomes.Add("Ronaldo");       // 8
            nomes.Add("Carlos");        // 9
            nomes.Add("Cesar");         // 10 -> ÚLTIMO 11 (Elemento número 11)

            // Relacão entre a QUANTIDADE de elementos na coleção e o ÍNDICE dos elementos
            // SE O for começa em ZERO ele vai ATÉ (inclusivo) QUANTIDADE - 1 (ou, em outras palavras "< QUANTIDADE")


            Console.WriteLine($"O tamanho da lista é {nomes.Count}");
            for (int i = 0; i < nomes.Count; i++)
            {
                if (i % 2 == 1) // se for ímpar
                    continue;

                var nomeAluno = nomes[i];
                Console.WriteLine($"Aluno na posição {i} é {nomeAluno}");
            }


            // para cada -> para cada item da coleção, faça ALGUMA COISA
            var contador = 0;
            foreach (var aluno in nomes)
            {
                Console.WriteLine($"Aluno: {aluno} (com foreach)");
                Console.WriteLine($"Aluno na posição {contador} é {aluno}");
                Console.WriteLine();

                contador++;
            }

            // Existe um Luiz na nossa turma?
            var posicao = -1;
            contador = 0;
            foreach (var aluno in nomes)
            {
                if (aluno.Contains("Luiz"))
                {
                    posicao = contador;
                    Console.WriteLine($"Existe um aluno com nome Luiz na turma!");
                    break;
                }

                contador++;
            }

            if (posicao != -1)
            {
                Console.WriteLine($"Luiz encontrado na posição {posicao}.");
            }
            else
            {
                Console.WriteLine($"João não encontrado.");
            }

            ExecuteLoop();
            Console.WriteLine("Finalizou os Loops");
        }

        private static void ExecuteLoop()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = i; j < 5; j++)
                {
                    if (i == 3 && j == 4)
                    {
                        return;
                    }
                    Console.Write($"({i},{j}) ");
                }
            }
        }
    }
}