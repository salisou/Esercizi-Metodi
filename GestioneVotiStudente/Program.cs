
namespace GestioneVotiStudente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MostraMenu();
            string scelta = Console.ReadLine();

            switch (scelta) // Controlla cosa ha scelto l'utente 
            {
                case "1": // Se l'utente sceglie uno
                    string nome = InserisciNome();

                    double v1 = InserisciVoto(1); // Inserisce primo voto
                    double v2 = InserisciVoto(2); // Inserisce secondo voto
                    double v3 = InserisciVoto(3); // Inserisce trezo voto

                    double media = CalcolaMedia(v1, v2, v3); // Calcola la Media

                    MostraRisultato(nome, media); // Mostra il risultato
                    break;
                case "0":
                    Console.WriteLine("Uscita del programma. Arrivederci!👋");
                    break;

                default:
                    Console.WriteLine("Scelta non valida.⛔"); // Messaggio di errore 
                    break; // Esce dello switch
            }
        }

        // Mostra il menu principale
        static void MostraMenu()
        {
            Console.WriteLine("\n=== GESTIONE VOTI STUDENTE===");
            Console.Write("1) Inserisci voti");
            Console.Write("0) Esci");
            Console.Write("Scelta: ");
        }

        // Inserisce nome studente
        static string InserisciNome()
        {
            Console.Write("Inserisci nome studente: ");
            return Console.ReadLine();
        }

        // Inserisce voto con controllo validità
        static double InserisciVoto(int numeroVoto)
        {
            double voto; // Variabile che conterra il voto

            while (true)
            {
                Console.Write($"Inserisci voto {numeroVoto} {0 - 10}"); // CHiede il voto

                bool valido = double.TryParse(Console.ReadLine(), out voto);

                //Controllo se il numero è valido e compreso tra 0 e 10
                if (valido && voto >= 0 && voto <= 10)
                {
                    return voto;
                }

                Console.WriteLine("⚠️Voto non valido. Riprova.");
            }
        }

        // Calcola media
        static double CalcolaMedia(double a, double b, double c)
        {
            return (a + b + c) / 3; //Somma i voti e divide per 3
        }

        // Mostra risultato finale
        static void MostraRisultato(string nome, double media)
        {
            Console.WriteLine($"\nNome dello studente: {nome}");
            Console.WriteLine($"La media: {media:F2} "); // Stampa la media con 2 decimali

            if (media < 6)
            {
                Console.WriteLine("Esito: Bocciato");
            }
            else if (media < 8) // se la media tra 6 e 8 
            {
                Console.WriteLine("Esito: Sufucente");
            }
            else
            {
                Console.WriteLine("Esito: Promosso(a) con Merito!🎉");
            }
        }
    }
}
