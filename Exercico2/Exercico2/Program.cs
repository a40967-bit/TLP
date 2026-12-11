namespace Exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Artista artista1 = new Artista(1, "Agatha", "Portuguesa");
            //Introduz +2 artistas
            artista1.Apresentar();

            Artista artista2 = new Artista(2, "Luis", "Italiano");
            artista2.Apresentar();

            Artista artista3 = new Artista(3, "Rafael", "Brasileiro");
            artista3.Apresentar();

            Console.ReadKey();

        }
    }
} 
