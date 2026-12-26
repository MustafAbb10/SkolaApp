using System;
using System.Collections.Generic;

namespace SkolaApp.Models;

public partial class Kurser
{
    public int KursId { get; set; }

    public string Kursnamn { get; set; } = null!;

    public int Poäng { get; set; }

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();
}
