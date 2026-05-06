namespace Basics13.Taschenrechner
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Taschenrechner für die vier Grundrechenarten");
            Console.WriteLine("-------------------------------------------");

            string weiter;

            do
            {
                Console.Write("Bitte erste Zahl eingeben: ");
                double zahl1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Bitte Rechenzeichen eingeben (+, -, *, /): ");
                string rechenzeichen = Console.ReadLine();

                Console.Write("Bitte zweite Zahl eingeben: ");
                double zahl2 = Convert.ToDouble(Console.ReadLine());

                double ergebnis;

                switch (rechenzeichen)
                {
                    case "+":
                        ergebnis = zahl1 + zahl2;
                        Console.WriteLine($"Ergebnis: {ergebnis}");
                        break;

                    case "-":
                        ergebnis = zahl1 - zahl2;
                        Console.WriteLine($"Ergebnis: {ergebnis}");
                        break;

                    case "*":
                        ergebnis = zahl1 * zahl2;
                        Console.WriteLine($"Ergebnis: {ergebnis}");
                        break;

                    case "/":
                        if (zahl2 == 0)
                        {
                            Console.WriteLine("Division durch 0 ist nicht erlaubt.");
                        }
                        else
                        {
                            ergebnis = zahl1 / zahl2;
                            Console.WriteLine($"Ergebnis: {ergebnis}");
                        }

                        break;

                    default:
                        Console.WriteLine("Ungültiges Rechenzeichen.");
                        break;
                }

                Console.Write("Möchtest du noch eine Rechnung durchführen? (j/n): ");
                weiter = Console.ReadLine();
                Console.WriteLine();

            } while (weiter.ToLower() == "j");
        }
    }
}
