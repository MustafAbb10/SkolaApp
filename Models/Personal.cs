using System;
using System.Collections.Generic;

namespace SkolaApp.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public int BefattningId { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string? Epost { get; set; }

    public virtual Befattningar Befattning { get; set; } = null!;

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();

    public virtual ICollection<Klasser> Klassers { get; set; } = new List<Klasser>();
}
