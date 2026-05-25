namespace Analise_de_Algoritmos_T3
{
    internal class Program
    {
        // Questão 1: Busca binária em vetor ordenado (divisão e conquista)
        public static int BuscaBinaria(int[] arr, int alvo, int esq, int dir)
        {
            if (esq > dir)
            {
                return -1;
            }

            int meio = (esq + dir) / 2;
            if (arr[meio] == alvo)
            {
                return meio;
            } else if (arr[meio] > alvo)
            {
                return BuscaBinaria(arr, alvo, esq, meio - 1);
            } else
            {
                return BuscaBinaria(arr, alvo, meio + 1, dir);
            }
        }

        // Questão 2: Encontrar índice i onde A[i] == i (vetor ordenado)
        public static int EncontrarIndiceIgualValor(int[] arr, int esq, int dir)
        {
            if (esq > dir)
            {
                return -1;
            }

            int meio = (esq + dir) / 2;
            if (arr[meio] == meio)
            {
                return meio;
            } else if (arr[meio] > meio)
            {
                return EncontrarIndiceIgualValor(arr, esq, meio - 1);
            } else
            {
                return EncontrarIndiceIgualValor(arr, meio + 1, dir);
            }
        }

        // Questão 3: Inverter string usando divisão e conquista
        public static string InverterString(string s)
        {
            if (s.Length <= 1)
            {
                return s;
            }

            int meio = s.Length / 2;
            string esq = s.Substring(0, meio);
            string dir = s.Substring(meio);

            if (esq.Length > 2)
            {
                InverterString(esq);
            }

            if (dir.Length > 2)
            {
                InverterString(dir);
            }

            return InverterString(dir) + InverterString(esq);
        }

        // Questão 4: Encontrar elemento majoritário (mais da metade) usando divisão e conquista
        public static int? EncontrarMajoritario(int[] arr, int esq, int dir)
        {
            if (esq == dir)
            {
                return arr[esq];
            }

            int meio = (esq + dir) / 2;
            int? candidatoEsq = EncontrarMajoritario(arr, esq, meio);
            int? candidatoDir = EncontrarMajoritario(arr, meio + 1, dir);

            if (candidatoEsq == candidatoDir)
            {
                return candidatoEsq;
            }

            int contEsq = ContarOcorrencias(arr, candidatoEsq, esq, dir);
            int contDir = ContarOcorrencias(arr, candidatoDir, esq, dir);

            int tamanho = dir - esq + 1;
            if (contEsq > tamanho / 2)
            {
                return candidatoEsq;
            }

            if (contDir > tamanho / 2)
            {
                return candidatoDir;
            }

            return null;
        }

        private static int ContarOcorrencias(int[] arr, int? valor, int esq, int dir)
        {
            if (valor == null)
            {
                return 0;
            }

            int count = 0;

            for (int i = esq; i <= dir; i++)
            {
                if (arr[i] == valor)
                {
                    count++;
                }
            }
            return count;
        }

        static void Main(string[] args)
        {
            // Questão 1
            // Dado um vetor ordenado A você precisa verificar se um determinado valor existe e qual é o indice dele no vetor.
            // Utilize um algoritmo de divisão e conquista para solucionar este problema
            int[] ordenado = { 1, 3, 5, 7, 9, 11 };
            int alvo = 7;
            int idx = BuscaBinaria(ordenado, alvo, 0, ordenado.Length - 1);
            Console.WriteLine($"Questão 1: Índice do {alvo} = {idx}");

            // Questão 2
            // Dado um vetor ordenado A encontre um valor i onde A[i]=i, ou seja, encontre um valor no vetor A que seu elemento tenha o mesmo valor que o seu índice.
            // Exemplo de entrada [-1,-1,1,3,8,9], valor esperado “3”
            int[] arr2 = { -1, -1, 1, 3, 8, 9 };
            int i = EncontrarIndiceIgualValor(arr2, 0, arr2.Length - 1);
            Console.WriteLine($"Questão 2: Índice i com A[i]=i = {i}");

            // Questão 3
            // Faça um algortmo de divisão e conquista para inverter uma string.
            // Exemplo, para a string “FURB” o resultado deve ser “BRUF”
            string str = "FURB";
            string invertida = InverterString(str);
            Console.WriteLine($"Questão 3: '{str}' invertida = '{invertida}'");

            // Questão 4
            // Assumindo que existe um vetor A de valores não ordenados, queremos saber qual é o valor que representa a maioria.
            // Para um valor ser a maioria, a quantidade do mesmo valor deve ser maior que o tamanho/2, ou seja, 50% + 1 dos elementos devem ter o mesmo valor para que ele seja considerado maioria.
            // Entretanto estes elementos possuem algumas restrições, não é possível determinar se um valor é maior ou menor que outro, apenas podemos atestar que um valor é igual ou diferente que outro.
            // A partir desta premissa, desenvolva um algoritmo de divisão e conquista que encontre o valor que representa a maioria neste vetor.
            // Como exemplo pode utilizar o vetor [1,2,1,1,3], valor esperado “1”
            int[] arr4 = { 1, 2, 1, 1, 3 };
            int? maioria = EncontrarMajoritario(arr4, 0, arr4.Length - 1);
            Console.WriteLine($"Questão 4: Elemento majoritário = {maioria}");
        }
    }
}
