using System.Collections.Generic;
using System.Drawing;
using System.Runtime.ConstrainedExecution;

namespace Analise_de_Algoritmos_T3
{
    internal class Program
    {
        private static void Questao1(int capacidade, List<(string nome, int peso, int valor)> itens)
        {
            ResolverMochila(itens, capacidade, "Questão 1");
        }

        private static void Questao2(int capacidade, List<(string nome, int peso, int valor)> itens)
        {
            ResolverMochila(itens, capacidade, "Questão 2");
        }

        private static void Questao3(string palavra1, string palavra2)
        {
            string resultado = MaiorSubstringComum(palavra1, palavra2);
            Console.WriteLine($"Questão 3: Maior substring comum entre \"{palavra1}\" e \"{palavra2}\" é \"{resultado}\"");
        }

        private static void ResolverMochila(List<(string nome, int peso, int valor)> itens, int capacidade, string titulo)
        {
            int n = itens.Count;
            int[,] dp = new int[n + 1, capacidade + 1];
            bool[,] selecionado = new bool[n + 1, capacidade + 1];

            for (int i = 1; i <= n; i++)
            {
                var (nome, peso, valor) = itens[i - 1];
                for (int c = 0; c <= capacidade; c++)
                {
                    if (peso > c)
                    {
                        dp[i, c] = dp[i - 1, c];
                        selecionado[i, c] = false;
                    }
                    else
                    {
                        int pegar = dp[i - 1, c - peso] + valor;
                        int pular = dp[i - 1, c];
                        if (pegar > pular)
                        {
                            dp[i, c] = pegar;
                            selecionado[i, c] = true;
                        }
                        else
                        {
                            dp[i, c] = pular;
                            selecionado[i, c] = false;
                        }
                    }
                }
            }

            int valorMaximo = dp[n, capacidade];
            List<string> itensEscolhidos = new List<string>();
            int resto = capacidade;
            for (int i = n; i > 0; i--)
            {
                if (selecionado[i, resto])
                {
                    itensEscolhidos.Add(itens[i - 1].nome);
                    resto -= itens[i - 1].peso;
                }
            }
            itensEscolhidos.Reverse();

            Console.WriteLine($"{titulo}:");
            Console.WriteLine($"Valor máximo: {valorMaximo}");
            Console.WriteLine($"Itens escolhidos: {string.Join(", ", itensEscolhidos)}\n");
        }

        private static string MaiorSubstringComum(string a, string b)
        {
            int m = a.Length;
            int n = b.Length;
            int[,] dp = new int[m + 1, n + 1];
            int tamanhoMaximo = 0;
            int posicaoFinal = 0;

            for (int i = 1; i <= m; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (a[i - 1] == b[j - 1])
                    {
                        dp[i, j] = dp[i - 1, j - 1] + 1;
                        if (dp[i, j] > tamanhoMaximo)
                        {
                            tamanhoMaximo = dp[i, j];
                            posicaoFinal = i;
                        }
                    }
                    else
                    {
                        dp[i, j] = 0;
                    }
                }
            }

            if (tamanhoMaximo == 0) return "";
            return a.Substring(posicaoFinal - tamanhoMaximo, tamanhoMaximo);
        }

        static void Main(string[] args)
        {
            // Questão 1
            // Durante no exemplo da mochila, no qual estávamos decidindo qual item pegar para maximizar o lucro, sendo que os itens eram:
            // -Violão, 1kg, 1500R$
            // -Rádio, 4Kg, 3000R$
            // -Notebook, 2Kg, 2000R$
            // Chegamos à conclusão que o ideal era levar o violão e o Notebook, totalizando 3500R$.
            // Agora imagine que além das opções conhecidas podemos levar:
            // -Iphone 1Kg, 2000R$
            // -Mp3, 1Kg, 1000R$
            // Qual seria a combinação destes itens que retornaria o maior valor ?
            int capacidade = 4;
            List<(string nome, int peso, int valor)> itens = new List<(string nome, int peso, int valor)> {
                ("Violão", 1, 1500),
                ("Rádio", 4, 3000),
                ("Notebook", 2, 2000),
                ("Iphone", 1, 2000),
                ("Mp3", 1, 1000)
            };
            Questao1(capacidade, itens);

            // Questão 2
            // Imagine que você está indo para um acampamento, sua mochila tem capacidade de 6Kg.
            // Sendo assim, você pode escolher entre os itens abaixo para levar.
            // Cada item tem um valor, e quanto mais alto este valor, mais importante o item é:
            // -Água, 3kg, 10
            // - Livro, 1 kg, 3
            // - Comida, 2 kg, 9
            // - Casaco, 2kg, 5
            // - Câmera, 1kg, 6
            // Qual conjunto de itens ideal você deve levar?
            int capacidade2 = 6;
            List<(string nome, int peso, int valor)> itens2 = new List<(string nome, int peso, int valor)> {
                ("Água", 3, 10),
                ("Livro", 1, 3),
                ("Comida", 2, 9),
                ("Casaco", 2, 5),
                ("Câmera", 1, 6)
            };
            Questao2(capacidade2, itens2);

            // Questão 3
            // Faça uma tabela para calcular a maior substring entre as palavras “rato” e “grata”, qual vai ser a maior substring?
            Questao3("rato", "grata");
        }

    }
}

