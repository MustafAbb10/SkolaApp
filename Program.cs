using Microsoft.EntityFrameworkCore;
using SkolaApp.Data;
using SkolaApp.Models;

using var context = new SkolaDBContext(
    new DbContextOptionsBuilder<SkolaDBContext>()
        .UseSqlServer(@"Server=MMAA\SQLEXPRESS;Database=SkolaDB;Integrated Security=True;TrustServerCertificate=True;")
        .Options);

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
    Console.Write("\nVälj alternativ: ");

    string val = Console.ReadLine() ?? "";

    switch (val)
    {
        case "1":
        {
            Console.WriteLine("\nSortera efter:");
            Console.WriteLine("1. Förnamn");
            Console.WriteLine("2. Efternamn");
            Console.Write("Välj: ");

            string sorteraEfter = Console.ReadLine() ?? "";

            Console.WriteLine("\nSorteringsordning:");
            Console.WriteLine("1. Stigande (ASC) – A-Ö");
            Console.WriteLine("2. Fallande (DESC) – Ö-A");
            Console.Write("Välj: ");

            string sortering = Console.ReadLine() ?? "";

            var elever = context.Elevers.AsQueryable();

            if (sorteraEfter == "1")
            {
                elever = sortering == "2"
                    ? elever.OrderByDescending(e => e.Förnamn)
                    : elever.OrderBy(e => e.Förnamn);
            }
            else if (sorteraEfter == "2")
            {
                elever = sortering == "2"
                    ? elever.OrderByDescending(e => e.Efternamn)
                    : elever.OrderBy(e => e.Efternamn);
            }
            else
            {
                Console.WriteLine("Ogiltigt val.");
                break;
            }

            Console.WriteLine("\nAlla elever:");

            foreach (var elev in elever.ToList())
            {
                Console.WriteLine($"{elev.Förnamn} {elev.Efternamn}");
            }

            break;
        }

        case "2":
        {
            Console.WriteLine("\nAlla klasser:");

            var klasser = context.Klassers.ToList();

            foreach (var klass in klasser)
            {
                Console.WriteLine($"{klass.KlassId}. {klass.Klassnamn}");
            }

            Console.Write("\nVälj klass-ID: ");

            if (!int.TryParse(Console.ReadLine(), out int klassId))
            {
                Console.WriteLine("Ogiltigt klass-ID.");
                break;
            }

            var valdKlass = context.Klassers
                .Include(k => k.Elevers)
                .FirstOrDefault(k => k.KlassId == klassId);

            if (valdKlass == null)
            {
                Console.WriteLine("Klassen finns inte.");
                break;
            }

            Console.WriteLine($"\nElever i {valdKlass.Klassnamn}:");

            foreach (var elev in valdKlass.Elevers)
            {
                Console.WriteLine($"{elev.Förnamn} {elev.Efternamn}");
            }

            break;
        }

        case "3":
        {
            Console.Write("\nFörnamn: ");
            string förnamn = Console.ReadLine() ?? "";

            Console.Write("Efternamn: ");
            string efternamn = Console.ReadLine() ?? "";

            Console.Write("Personnummer: ");
            string personnummer = Console.ReadLine() ?? "";

            Console.Write("E-post: ");
            string epost = Console.ReadLine() ?? "";

            Console.WriteLine("\nTillgängliga klasser:");

            foreach (var klass in context.Klassers.ToList())
            {
                Console.WriteLine($"{klass.KlassId}. {klass.Klassnamn}");
            }

            Console.Write("Välj klass-ID: ");

            if (!int.TryParse(Console.ReadLine(), out int nyKlassId))
            {
                Console.WriteLine("Ogiltigt klass-ID.");
                break;
            }

            bool klassFinns = context.Klassers.Any(k => k.KlassId == nyKlassId);

            if (string.IsNullOrWhiteSpace(förnamn) ||
                string.IsNullOrWhiteSpace(efternamn) ||
                string.IsNullOrWhiteSpace(personnummer) ||
                !klassFinns)
            {
                Console.WriteLine("Kontrollera uppgifterna och försök igen.");
                break;
            }

            var nyElev = new Elever
            {
                Förnamn = förnamn.Trim(),
                Efternamn = efternamn.Trim(),
                Personnummer = personnummer.Trim(),
                Epost = string.IsNullOrWhiteSpace(epost) ? null : epost.Trim(),
                KlassId = nyKlassId
            };

            context.Elevers.Add(nyElev);
            context.SaveChanges();

            Console.WriteLine("\nEleven har sparats i databasen!");

            break;
        }

        case "4":
        {
            Console.WriteLine("\nVisa personal:");
            Console.WriteLine("1. All personal");
            Console.WriteLine("2. Filtrera efter befattning");
            Console.Write("Välj: ");

            string personalVal = Console.ReadLine() ?? "";

            var personal = context.Personals
                .Include(p => p.Befattning)
                .AsQueryable();

            if (personalVal == "2")
            {
                Console.WriteLine("\nBefattningar:");

                foreach (var befattning in context.Befattningars.ToList())
                {
                    Console.WriteLine($"{befattning.BefattningId}. {befattning.Namn}");
                }

                Console.Write("Välj befattnings-ID: ");

                if (!int.TryParse(Console.ReadLine(), out int befattningId))
                {
                    Console.WriteLine("Ogiltigt ID.");
                    break;
                }

                personal = personal.Where(p => p.BefattningId == befattningId);
            }
            else if (personalVal != "1")
            {
                Console.WriteLine("Ogiltigt val.");
                break;
            }

            Console.WriteLine("\nPersonal:");

            foreach (var person in personal.ToList())
            {
                Console.WriteLine(
                    $"{person.Förnamn} {person.Efternamn} | {person.Epost} | {person.Befattning.Namn}");
            }

            break;
        }

        case "5":
        {
            Console.Write("\nFörnamn: ");
            string förnamn = Console.ReadLine() ?? "";

            Console.Write("Efternamn: ");
            string efternamn = Console.ReadLine() ?? "";

            Console.Write("E-post: ");
            string epost = Console.ReadLine() ?? "";

            Console.WriteLine("\nTillgängliga befattningar:");

            foreach (var befattning in context.Befattningars.ToList())
            {
                Console.WriteLine($"{befattning.BefattningId}. {befattning.Namn}");
            }

            Console.Write("Välj befattnings-ID: ");

            if (!int.TryParse(Console.ReadLine(), out int befattningId))
            {
                Console.WriteLine("Ogiltigt ID.");
                break;
            }

            bool befattningFinns = context.Befattningars
                .Any(b => b.BefattningId == befattningId);

            if (string.IsNullOrWhiteSpace(förnamn) ||
                string.IsNullOrWhiteSpace(efternamn) ||
                !befattningFinns)
            {
                Console.WriteLine("Kontrollera uppgifterna och försök igen.");
                break;
            }

            var nyPersonal = new Personal
            {
                Förnamn = förnamn.Trim(),
                Efternamn = efternamn.Trim(),
                Epost = string.IsNullOrWhiteSpace(epost) ? null : epost.Trim(),
                BefattningId = befattningId
            };

            context.Personals.Add(nyPersonal);
            context.SaveChanges();

            Console.WriteLine("\nPersonalen har sparats i databasen!");

            break;
        }

        case "6":
            körProgram = false;
            Console.WriteLine("Programmet avslutas.");
            continue;

        default:
            Console.WriteLine("Ogiltigt val.");
            break;
    }

    Console.WriteLine("\nTryck Enter för att fortsätta...");
    Console.ReadLine();
}

