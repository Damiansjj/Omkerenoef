// See https://aka.ms/new-console-template for more information
using System.Globalization;

namespace Omkeren
{ 
    class Program
    {
static void Main(string[] args)
        {
            bool doorgaan = true;
            while (doorgaan)
            {
                Console.Clear();
                Console.WriteLine(" Omkeren app ");
                Console.WriteLine("kies een methode om de string om te keren.");
                Console.WriteLine("1. For-loop");
                Console.WriteLine("2. While-loop");
                Console.WriteLine("3. Do-while-loop");
                Console.WriteLine("4. Recursie");
                Console.WriteLine("5. Afsluiten");
                Console.Write("Uw keuze: ");

                string keuze = Console.ReadLine();

                if (keuze == "5")
                { doorgaan = false;
                    continue;
                }

                Console.Write("Geef een string in: ");
                string input = Console.ReadLine();
                switch (keuze)
                {
                    case "1":
                        Console.WriteLine("Resultaat (for-loop): " + OmkerenMetFor(input));
                        break;
                    case "2":
                        Console.WriteLine("Resultaat (while-loop): " + OmkerenMetWhile(input));
                        break;
                    case "3":
                        Console.WriteLine("Resultaat (do-while-loop): " + OmkerenMetDoWhile(input));
                        break;
                    case "4":
                        Console.WriteLine("Resultaat (recursie): " + OmkerenMetRecursie(input));
                        break;
                    default:
                        Console.WriteLine("Ongeldige keuze, prober opnieuw");
                        break;
                }
                Console.WriteLine("\nDRuk op een toets om verder te gaan...");
                Console.ReadKey();
            }
        }
static string OmkerenMetFor(string tekst)
{
    string resultaat = "";
    for (int i = tekst.Length - 1; i >= 0; i--)
    {
        resultaat += tekst[i];
    }
    return resultaat;
}

static string OmkerenMetWhile(String  tekst)
{
    string resultaat = "";
    int i = tekst.Length - 1;
    while (i >= 0)
    {
        resultaat += tekst[i];
        i--;
    }
    return resultaat;
}

static string OmkerenMetDoWhile(String tekst)
{
    if (tekst.Length == 0) return "";

    string resultaat = "";
    int i = tekst.Length - 1;
    do
    {
        resultaat += tekst[i];
        i--;
    } while (i >= 0);
    return resultaat;
}

static string OmkerenMetRecursie(string  tekst)
{
    if(tekst.Length <= 1) 
        return tekst;
    return tekst[tekst.Length - 1] + OmkerenMetRecursie(tekst.Substring(0, tekst.Length - 1));
}
}
}