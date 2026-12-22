using System.Text;
using Parcare.Application.Interfaces;

namespace Parcare.UI;

public class ConsoleUserInterface : IUserInterface
{
    public void AfiseazaMesaj(string mesaj) => Console.WriteLine(mesaj);

    public void AfiseazaEroare(string mesaj)
    {
        ConsoleColor culoareVeche = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[EROARE] {mesaj}");
        Console.ForegroundColor = culoareVeche;
    }

    public string CitesteText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public string CitesteParola(string prompt)
    {
        Console.Write(prompt);

        if (Console.IsInputRedirected)
            return Console.ReadLine() ?? string.Empty;

        var parola = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo tasta = Console.ReadKey(intercept: true);

            if (tasta.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return parola.ToString();
            }

            if (tasta.Key == ConsoleKey.Backspace && parola.Length > 0)
            {
                parola.Remove(parola.Length - 1, 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(tasta.KeyChar))
            {
                parola.Append(tasta.KeyChar);
                Console.Write('*');
            }
        }
    }
}