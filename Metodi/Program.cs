namespace Metodi
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            int num1 = 5;
            int num2 = 10;

            // Chiamata al metodo Somma
            int risultato = Somma(num1, num2);
            Console.WriteLine($"La somma di {num1} e {num2} è: {risultato}");

            // Chiamata al metodo Differenza
            risultato = Differenza(num1, num2);
            Console.WriteLine($"La differenza di {num1} e {num2} è: {risultato}");

            // Chiamata al metodo Prodotto
            risultato = Prodotto(num1, num2);
            Console.WriteLine($"Il prodotto di {num1} e {num2} è: {risultato}");

            // Chiamata al metodo Somma con numeri decimali
            double num3 = 5.5;
            double num4 = 10.5;
            double risultatoDecimale = Somma(num3, num4);
            Console.WriteLine($"La somma di {num3} e {num4} è: {risultatoDecimale}");

            // Stampa Saluta 
            Saluta("Moussa");
            StampaInfo("Giorgio", 35);

            string msg = "ciao dev di talentForm!";
            StampaInMaiuscolo(msg);

        }

        // Metedo che restituisce la somma di due numeri
        static int Somma(int a, int b)
        {
            return a + b;
        }

        // Metodo che restituisce la differenza di due numeri
        static int Differenza(int a, int b)
        {
            return a - b;
        }

        // Metodo che restituisce il prodotto di due numeri
        static int Prodotto(int a, int b)
        {
            return a * b;
        }

        // Medodi Overload: 
        static double Somma(double a, double b)
        {
            return a + b;
        }

        static void Saluta(string nome)
        {
            Console.WriteLine("Ciao, " + nome + "!");
        }


        static void StampaInfo(string nome)
        {
            Console.WriteLine("Nome: " + nome);
        }

        static void StampaInfo(string nome, int età)
        {
            Console.WriteLine("Nome: " + nome + ", Età: " + età);
        }

        public static void StampaInMaiuscolo(this string str)
        {
            Console.WriteLine(str.ToUpper());
        }
    }
}
