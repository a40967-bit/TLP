using System;
namespace Exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            int id = 1;
            string nome;
            string nacionalidade;

            //Variável para guardar um unico artista
            Artista artista = null;

            do
            {
                //Apresentar o menu
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("0 - Sair do Programa");
                Console.WriteLine("1 - Criar Artista");
                Console.WriteLine("2 - Listar todos os Artistas");

                Console.Write("Escolha uma Opção: ");

                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("\nA terminar o programa...");
                        break;
                    case 1:
                        //Pedir os dados do artista
                        Console.WriteLine("\nNome do Artista: ");
                        nome = Console.ReadLine();

                        Console.WriteLine("Nacionalidade: ");
                        nacionalidade = Console.ReadLine();

                        //Criar o objeto artita
                        artista = new Artista(id, nome, nacionalidade);

                        Console.WriteLine("\n--- Dados do Artista ---");
                        artista.Apresentar();

                        id++;
                        break;

                    case 2:
                        //Listar Artita
                        Console.WriteLine("\n===== LISTA DE ARTISTAS =====");

                        if (artista == null)
                        {
                            Console.WriteLine("Não existem artistas registados.");
                        }
                        else
                        {
                            artista.Apresentar();
                        }
                        break;

                    default:
                        Console.WriteLine("\nOpção Inválida!");
                        break;

                }


            }
            while (opcao != 0);



        } 
    }   
}



