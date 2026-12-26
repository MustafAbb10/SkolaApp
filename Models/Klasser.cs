using System;
using System.Collections.Generic;

namespace SkolaApp.Models;

public partial class Klasser
{
    public int KlassId { get; set; }

    public string Klassnamn { get; set; } = null!;

    public int MentorId { get; set; }

    public virtual ICollection<Elever> Elevers { get; set; } = new List<Elever>();

    public virtual Personal Mentor { get; set; } = null!;
}
