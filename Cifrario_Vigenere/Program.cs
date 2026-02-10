namespace Cifrario_Vigenere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Insirisci una frase da cifrere");
            string frase = Console.ReadLine();

            Console.WriteLine("Insirisci la chiave");
            string chiave = Console.ReadLine();

            char[] aParola = frase.ToCharArray();
            char[] alfabeto = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
        }
    }
}
