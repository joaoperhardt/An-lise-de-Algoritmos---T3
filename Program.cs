namespace Analise_de_Algoritmos_T3
{
    internal class Program
    {
        private static void Questao1((int id, int volume)[] itens, int capacidade)
        {
            var ordenados = itens.OrderByDescending(i => i.volume).ToList();
            List<int> selecionados = new List<int>();
            int carga = 0;

            foreach (var item in ordenados)
            {
                if (carga + item.volume <= capacidade)
                {
                    selecionados.Add(item.id);
                    carga += item.volume;
                }
            }

            Console.WriteLine("Questão 1 - Itens selecionado: " + string.Join(", ", selecionados));
            Console.WriteLine("Carga total: " + carga + " litros");
            Console.WriteLine("Solução ótima seria 40+25+20+15 = 100 litros. Algoritmo guloso não retorna solução ótima.\n");
        }

        private static void Questao2((string nome, int valor, int tempo)[] lugares, int dias)
        {
            var ordenados = lugares.OrderByDescending(l => (double)l.valor / l.tempo).ToList();
            List<string> visitados = new List<string>();
            int tempoUsado = 0;
            int pontos = 0;
            foreach (var lugar in ordenados)
            {
                if (tempoUsado + lugar.tempo <= dias)
                {
                    visitados.Add(lugar.nome);
                    tempoUsado += lugar.tempo;
                    pontos += lugar.valor;
                }
            }
            Console.WriteLine("Questão 2 - Lugares visitados (critério valor/tempo): " + string.Join(", ", visitados));
            Console.WriteLine("Pontos totais: " + pontos + ", tempo usado: " + tempoUsado + " dias");
            Console.WriteLine("Solução gulosa não garante solução ótima para o problema da mochila 0/1.\n");
        }

        private static void Questao3(HashSet<string> estadosAlvo, Dictionary<string, HashSet<string>> estacoes)
        {
            HashSet<string> cobertos = new HashSet<string>();
            List<string> selecionadas = new List<string>();
            while (cobertos.SetEquals(estadosAlvo) == false)
            {
                string melhorEstacao = null;
                int maxCobertura = 0;
                foreach (var estacao in estacoes)
                {
                    if (selecionadas.Contains(estacao.Key))
                    {
                        continue;
                    }
                    int naoCobertos = estacao.Value.Count(e => !cobertos.Contains(e.ToUpper()));
                    if (naoCobertos > maxCobertura)
                    {
                        maxCobertura = naoCobertos;
                        melhorEstacao = estacao.Key;
                    }
                }
                if (melhorEstacao == null)
                {
                    break;
                }
                selecionadas.Add(melhorEstacao);
                foreach (var estado in estacoes[melhorEstacao])
                {
                    cobertos.Add(estado.ToUpper());
                }
            }
            Console.WriteLine("Questão 3 - Estações selecionadas: " + string.Join(", ", selecionadas));
            Console.WriteLine("Estados cobertos: " + string.Join(", ", cobertos.OrderBy(e => e)));
        }

        static void Main(string[] args)
        {
            // Questão 1
            // Imagine que você trabalha em uma empresa do ramo logístico, nesta empresa sua função é criar um algoritmo que utilize ao máximo a capacidade de um caminhão.
            // Um caminhão tem sua capacidade em litros, por sua vez, um item tem um identificador (id) e um volume que ele ocupa em litros.
            // Dado um caminhão com capacidade de 100 litros e os itens 1,2,3,4,5 com 40, 30, 25, 20, 15 litros de volume respectivamente.
            // Faça um algoritmo guloso para resolver este impasse. Seu algoritmo é capaz de retornar a solução ótima?
            (int id, int volume)[] itens = { (1, 40), (2, 30), (3, 25), (4, 20), (5, 15) };
            Questao1(itens, 100);

            // Questão 2
            // Você está viajando para a Europa e tem sete dias para visitar o maior número de lugares.
            // Para cada lugar você atribui um valor (o quanto deseja ver) e estima quanto tempo demora.
            // Como maximizar o total de pontos (passar por todos os lugares que realmente quer ver) durante sua estadia?
            // Proponha uma solução gulosa. Ela lhe dará a solução ideal?

            (string nome, int valor, int tempo)[] lugares = { ("Lugar A", 10, 2), ("Lugar B", 5, 1), ("Lugar C", 8, 3), ("Lugar D", 20, 4), ("Lugar E", 3, 1) };
            Questao2(lugares, 7);

            // Questão 3
            // Você trabalha na equipe de marketing de uma empresa e precisa definir quais estações de rádio você vai anunciar seu produto.
            // Porém cada estação possui seus custos e uma cobertura, você deseja contratar o mínimo possível de estações, mas ao mesmo tempo atingir os estados alvo da campanha.
            // Considere a tabela abaixo com as estações de rádio, bem como, com a sua cobertura.
            // Você deseja anunciar seu produto nos estados MT, RJ, ES, SP, SC, RS, PR e MS.
            // Faça um algoritmo guloso que encontre quais estações você deve contratar para divulgar o seu produto
            HashSet<string> estadosAlvo = new HashSet<string> { "MT", "RJ", "ES", "SP", "SC", "RS", "PR", "MS" };
            Dictionary<string, HashSet<string>> estacoes = new Dictionary<string, HashSet<string>> {
                { "Kum", new HashSet<string> { "sp", "sc", "rs" } },
                { "Kdois", new HashSet<string> { "rj", "sp", "mt" } },
                { "Ktres", new HashSet<string> { "es", "sc", "pr" } },
                { "Kquatro", new HashSet<string> { "sc", "rs" } },
                { "Kcinco", new HashSet<string> { "pr", "ms" } }
            };
            Questao3(estadosAlvo, estacoes);
        }

    }
}

