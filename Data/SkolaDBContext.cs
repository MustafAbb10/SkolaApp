
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SkolaApp.Data;
using SkolaApp.Models;

namespace SkolaApp
{
    internal class Program
    {
        private static readonly string connectionString =
            @"Server=MMAA\SQLEXPRESS;Database=SkolaDB;Integrated Security=True;TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<SkolaDBContext>()
                .UseSqlServer(connectionString)
                .Options;

            using var context = new SkolaDBContext(options);

            bool körProgram = true;

            while (körProgram)
            {
                Console.Clear();

                Console.WriteLine("===== SKOLAAPP =====");
                Console.WriteLine("1. Visa alla elever");
                Console.WriteLine("2. Visa elever i en klass");
                Console.WriteLine("3. Lägg till elev");
                Console.WriteLine("4. Visa personal");
                Console.WriteLine("5. Lägg till personal");
                Console.WriteLine("6. Avsluta");
                Console.WriteLine();
                Console.Write("Välj alternativ: ");

                string? val = Console.ReadLine();

                Console.Clear();

                switch (val)
                {
                    case "1":
                        VisaAllaElever(context);
                        Paus();
                        break;

                    case "2":
                        VisaEleverIKlass(context);
                        Paus();
                        break;

                    case "3":
                        LäggTillElev(context);
                        Paus();
                        break;

                    case "4":
                        VisaPersonal(context);
                        Paus();
                        break;

                    case "5":
                        LäggTillPersonal(context);
                        Paus();
                        break;

                    case "6":
                        körProgram = false;
                        Console.WriteLine("Programmet avslutas.");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        Paus();
                        break;
                }
            }
        }

        // 1. Visa alla elever med sortering
        static void VisaAllaElever(SkolaDBContext context)
        {
            Console.WriteLine("===== ALLA ELEVER =====");
            Console.WriteLine("1. Sortera efter förnamn");
            Console.WriteLine("2. Sortera efter efternamn");
            Console.Write("Välj sortering: ");

            string? sortering = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("Sorteringsordning:");
            Console.WriteLine("1. Stigande (ASC, A-Ö)");
            Console.WriteLine("2. Fallande (DESC, Ö-A)");
            Console.Write("Välj: ");

            string? ordning = Console.ReadLine();

            if (sortering != "1" && sortering != "2")
            {
                Console.WriteLine("Ogiltigt sorteringsval.");
                return;
            }

            if (ordning != "1" && ordning != "2")
            {
                Console.WriteLine("Ogiltig sorteringsordning.");
                return;
            }

            var elever = context.Elever
                .AsNoTracking();

            if (sortering == "1")
            {
                elever = ordning == "1"
                    ? elever.OrderBy(e => e.Förnamn)
                    : elever.OrderByDescending(e => e.Förnamn);
            }
            else
            {
                elever = ordning == "1"
                    ? elever.OrderBy(e => e.Efternamn)
                    : elever.OrderByDescending(e => e.Efternamn);
            }

            Console.WriteLine();
            Console.WriteLine("Elever:");

            foreach (var elev in elever.ToList())
            {
                Console.WriteLine($"{elev.Förnamn} {elev.Efternamn}");
            }
        }

        // 2. Visa elever i en vald klass
        static void VisaEleverIKlass(SkolaDBContext context)
        {
            Console.WriteLine("===== ELEVER I EN KLASS =====");

            var klasser = context.Klassers
                .AsNoTracking()
                .OrderBy(k => k.Klassnamn)
                .ToList();

            if (klasser.Count == 0)
            {
                Console.WriteLine("Det finns inga klasser.");
                return;
            }

            Console.WriteLine("Alla klasser:");

            foreach (var klass in klasser)
            {
                Console.WriteLine($"{klass.KlassId}. {klass.Klassnamn}");
            }

            Console.WriteLine();
            Console.Write("Välj klass-ID: ");

            if (!int.TryParse(Console.ReadLine(), out int klassId))
            {
                Console.WriteLine("Du måste ange ett giltigt ID.");
                return;
            }

            var valdKlass = context.Klassers
                .Include(k => k.Elevers)
                .AsNoTracking()
                .FirstOrDefault(k => k.KlassId == klassId);

            if (valdKlass == null)
            {
                Console.WriteLine("Klassen hittades inte.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Elever i klassen {valdKlass.Klassnamn}:");

            if (!valdKlass.Elevers.Any())
            {
                Console.WriteLine("Det finns inga elever i klassen.");
                return;
            }

            foreach (var elev in valdKlass.Elevers.OrderBy(e => e.Förnamn))
            {
                Console.WriteLine($"{elev.Förnamn} {elev.Efternamn}");
            }
        }

        // 3. Lägg till en ny elev
        static void LäggTillElev(SkolaDBContext context)
        {
            Console.WriteLine("===== LÄGG TILL ELEV =====");

            Console.Write("Förnamn: ");
            string förnamn = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Efternamn: ");
            string efternamn = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Personnummer (12 siffror): ");
            string personnummer = Console.ReadLine()?.Trim() ?? "";

            Console.Write("E-post: ");
            string? epost = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(förnamn) ||
                string.IsNullOrWhiteSpace(efternamn))
            {
                Console.WriteLine("Förnamn och efternamn måste anges.");
                return;
            }

            if (personnummer.Length != 12 ||
                !personnummer.All(char.IsDigit))
            {
                Console.WriteLine("Personnumret måste bestå av 12 siffror.");
                return;
            }

            if (context.Elever.Any(e => e.Personnummer == personnummer))
            {
                Console.WriteLine("Det personnumret finns redan i databasen.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Tillgängliga klasser:");

            var klasser = context.Klassers
                .AsNoTracking()
                .OrderBy(k => k.Klassnamn)
                .ToList();

            foreach (var klass in klasser)
            {
                Console.WriteLine($"{klass.KlassId}. {klass.Klassnamn}");
            }

            Console.Write("Välj klass-ID: ");

            if (!int.TryParse(Console.ReadLine(), out int klassId) ||
                !context.Klassers.Any(k => k.KlassId == klassId))
            {
                Console.WriteLine("Ogiltigt klass-ID.");
                return;
            }

            var nyElev = new Elever
            {
                Förnamn = förnamn,
                Efternamn = efternamn,
                Personnummer = personnummer,
                Epost = string.IsNullOrWhiteSpace(epost) ? null : epost,
                KlassId = klassId
            };

            try
            {
                context.Elever.Add(nyElev);6
                context.SaveChanges();

                Console.WriteLine();
                Console.WriteLine("Eleven har sparats i databasen!");
            }
            catch (DbUpdateException)
            {
                context.ChangeTracker.Clear();
                Console.WriteLine("Kunde inte spara eleven. Kontrollera uppgifterna.");
            }
        }

        // 4. Visa all personal eller filtrera efter befattning
        static void VisaPersonal(SkolaDBContext context)
        {
            Console.WriteLine("===== VISA PERSONAL =====");
            Console.WriteLine("1. All personal");
            Console.WriteLine("2. Filtrera efter befattning");
            Console.Write("Välj: ");

            string? val = Console.ReadLine();

            var personal = context.Personals
                .Include(p => p.Befattning)
                .AsNoTracking()
                .AsQueryable();

            if (val == "2")
            {
                Console.WriteLine();
                Console.WriteLine("Tillgängliga befattningar:");

                var befattningar = context.Befattningars
                    .AsNoTracking()
                    .OrderBy(b => b.Namn)
                    .ToList();

                foreach (var befattning in befattningar)
                {
                    Console.WriteLine($"{befattning.BefattningId}. {befattning.Namn}");
                }

                Console.Write("Välj befattnings-ID: ");

                if (!int.TryParse(Console.ReadLine(), out int befattningId) ||
                    !befattningar.Any(b => b.BefattningId == befattningId))
                {
                    Console.WriteLine("Ogiltigt befattnings-ID.");
                    return;
                }

                personal = personal.Where(p => p.BefattningId == befattningId);
            }
            else if (val != "1")
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            var resultat = personal
                .OrderBy(p => p.Efternamn)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Personal:");

            if (resultat.Count == 0)
            {
                Console.WriteLine("Ingen personal hittades.");
                return;
            }

            foreach (var person in resultat)
            {
                Console.WriteLine(
                    $"{person.Förnamn} {person.Efternamn} | {person.Epost} | {person.Befattning.Namn}");
            }
        }

        // 5. Lägg till ny personal
        static void LäggTillPersonal(SkolaDBContext context)
        {
            Console.WriteLine("===== LÄGG TILL PERSONAL =====");

            Console.Write("Förnamn: ");
            string förnamn = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Efternamn: ");
            string efternamn = Console.ReadLine()?.Trim() ?? "";

            Console.Write("E-post: ");
            string? epost = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(förnamn) ||
                string.IsNullOrWhiteSpace(efternamn))
            {
                Console.WriteLine("Förnamn och efternamn måste anges.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Tillgängliga befattningar:");

            var befattningar = context.Befattningars
                .AsNoTracking()
                .OrderBy(b => b.Namn)
                .ToList();

            foreach (var befattning in befattningar)
            {
                Console.WriteLine($"{befattning.BefattningId}. {befattning.Namn}");
            }

            Console.Write("Välj befattnings-ID: ");

            if (!int.TryParse(Console.ReadLine(), out int befattningId) ||
                !befattningar.Any(b => b.BefattningId == befattningId))
            {
                Console.WriteLine("Ogiltigt befattnings-ID.");
                return;
            }

            var nyPersonal = new Personal
            {
                Förnamn = förnamn,
                Efternamn = efternamn,
                Epost = string.IsNullOrWhiteSpace(epost) ? null : epost,
                BefattningId = befattningId
            };

            try
            {
                context.Personals.Add(nyPersonal);
                context.SaveChanges();

                Console.WriteLine();
                Console.WriteLine("Personalen har sparats i databasen!");
            }
            catch (DbUpdateException)
            {
                context.ChangeTracker.Clear();
                Console.WriteLine("Kunde inte spara personalen. Kontrollera uppgifterna.");
            }
        }

        // Paus innan menyn visas igen
        static void Paus()
        {
            Console.WriteLine();
            Console.Write("Tryck Enter för att fortsätta...");
            Console.ReadLine();
        }
    }
}
