using System;

class Programa
{
    static void Main()
    {
        string[] vetor = ["Nanda", "Erick", "Claudemir", "João", "Vitor", "Zago", "Rocha", "Maria", "Regiane", "Amor"];

        Console.Write("Digite o nome ou número que deseja buscar: ");
        string ?busca = Console.ReadLine();

        int posicaoEncontrada = -1;

        for (int i = 0; i < vetor.Length; i++)
        {
            if (vetor[i].Equals(busca, StringComparison.OrdinalIgnoreCase))
            {
                posicaoEncontrada = i;
                break;
            }
        }

        if (posicaoEncontrada != -1)
        {
            Console.WriteLine($"Valor '{busca}' encontrado na posição {posicaoEncontrada} do vetor.");
        }
        else
        {
            Console.WriteLine("Valor não encontrado no vetor.");
        }
    }
}
