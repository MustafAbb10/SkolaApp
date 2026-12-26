using System;
using System.Collections.Generic;

namespace SkolaApp.Models;

public partial class Elever
{
    public int ElevId { get; set; }

    public int KlassId { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Personnummer { get; set; } = null!;

    public string? Epost { get; set; }

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();

    public virtual Klasser Klass { get; set; } = null!;
}
