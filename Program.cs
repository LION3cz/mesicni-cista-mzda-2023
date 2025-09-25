using System;

namespace Mzda2023
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Výpočet čisté mzdy – ČR 2023");

            // Vstupy
            Console.Write("Zadejte hrubou mzdu (Kč): ");
            decimal hrubaMzda;
            while (!decimal.TryParse(Console.ReadLine(), out hrubaMzda) || hrubaMzda < 0)
            {
                Console.Write("Neplatný vstup. Zadejte kladné číslo pro hrubou mzdu: ");
            }

            Console.Write("Počet nezaopatřených dětí: ");
            int pocetDeti;
            while (!int.TryParse(Console.ReadLine(), out pocetDeti) || pocetDeti < 0)
            {
                Console.Write("Neplatný vstup. Zadejte celé číslo >= 0 pro počet dětí: ");
            }

            Console.Write("Jste držitel ZTP/P průkazu? (A/N): ");
            bool jeZTP = ReadYesNo();

            Console.Write("Jste student? (A/N): ");
            bool jeStudent = ReadYesNo();

            Console.Write("Jste zaměstnanec? (A/N): ");
            bool maProhlaseni = ReadYesNo();

            // Konstanty pro rok 2023
            const decimal socialniPojisteniZamestnanecSazba = 0.065m; // 6,5%
            const decimal zdravotniPojisteniZamestnanecSazba = 0.045m; // 4,5%

            const decimal danSazba15 = 0.15m;
            const decimal danSazba23 = 0.23m;

            // Slevy
            const decimal slevaNaPoplatnika = 2570m; 
            decimal slevaNaDeti = 0m;
            if (pocetDeti >= 1) slevaNaDeti += 1270m;
            if (pocetDeti >= 2) slevaNaDeti += 1860m;
            for (int i = 3; i <= pocetDeti; i++) slevaNaDeti += 2340m;


            // Výpočet daně a čisté mzdy
            decimal socialni = hrubaMzda * socialniPojisteniZamestnanecSazba;
            decimal zdravotni = hrubaMzda * zdravotniPojisteniZamestnanecSazba;

            decimal zakladDan = hrubaMzda - socialni - zdravotni;
            
            const decimal prumernaMzda = 40324m; 
            decimal limitSazby23 = prumernaMzda * 4;

            decimal danZaklad = zakladDan;
            decimal castPodLimit = Math.Min(danZaklad, limitSazby23);
            decimal castNadLimit = Math.Max(0m, danZaklad - limitSazby23);

            decimal dan = castPodLimit * danSazba15 + castNadLimit * danSazba23;

            // Sleva na poplatníka
            decimal sleva = 0m;
            const decimal slevaZTP = 1345m;
            if (maProhlaseni)
            {
                sleva += slevaNaPoplatnika;

                if (jeZTP)
                {
                    sleva += slevaZTP;
                }
            }
            // Studentská sleva
            if (jeStudent)
            {
                const decimal slevaStudent = 335m;
                sleva += slevaStudent;
            }
            // Sleva na děti 
            decimal danoveZvyhodneni = 0m;
            if (maProhlaseni)
            {
                danoveZvyhodneni = slevaNaDeti;
            }

            // Daň po slevách:
            decimal danPoSlevach = dan - sleva - danoveZvyhodneni;
            if (danPoSlevach < 0m) danPoSlevach = 0m; 

            // Daňový bonus
            decimal danovyBonus = 0m;
            if (maProhlaseni && danoveZvyhodneni > danPoSlevach)
            {
                danovyBonus = danoveZvyhodneni - danPoSlevach;
            }

            // Čistá mzda:
            decimal cistaMzda = hrubaMzda - socialni - zdravotni - danPoSlevach + danovyBonus;

            // Výstup
            Console.WriteLine();
            Console.WriteLine("Výsledky:");
            Console.WriteLine($"Hrubá mzda: {hrubaMzda:N2} Kč");
            Console.WriteLine($"Sociální pojištění (zaměstnanec): {socialni:N2} Kč");
            Console.WriteLine($"Zdravotní pojištění (zaměstnanec): {zdravotni:N2} Kč");
            Console.WriteLine($"Základ daně: {zakladDan:N2} Kč");
            Console.WriteLine($"Daň před slevami: {dan:N2} Kč");
            decimal slevaPoplatnik = maProhlaseni ? slevaNaPoplatnika : 0m;
            Console.WriteLine($"Sleva na poplatníka: {slevaPoplatnik:N2} Kč");
            Console.WriteLine($"Daňové zvýhodnění na děti: {danoveZvyhodneni:N2} Kč");
            Console.WriteLine($"Daň po slevách: {danPoSlevach:N2} Kč");
            Console.WriteLine($"Daňový bonus: {danovyBonus:N2} Kč");
            Console.WriteLine($"Čistá mzda: {cistaMzda:N2} Kč");

            // Informativně odvody zaměstnavatele
            decimal socialniZamestnavatel = hrubaMzda * 0.248m;
            decimal zdravotniZamestnavatel = hrubaMzda * 0.09m;
            Console.WriteLine($"Odvody zaměstnavatele – sociální: {socialniZamestnavatel:N2} Kč, zdravotní: {zdravotniZamestnavatel:N2} Kč");

            Console.WriteLine("Konec programu.");
        }

        static bool ReadYesNo()
        {
            while (true)
            {
                var s = Console.ReadLine().Trim().ToUpper();
                if (s == "A" || s == "ANO") return true;
                if (s == "N" || s == "NE") return false;
                Console.Write("Zadejte prosím A (ano) nebo N (ne): ");
            }
        }

    }
}
