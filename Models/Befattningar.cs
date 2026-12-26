using System;
using System.Collections.Generic;

namespace SkolaApp.Models;

public partial class Befattningar
{
    public int BefattningId { get; set; }

    public string Namn { get; set; } = null!;

    public virtual ICollection<Personal> Personals { get; set; } = new List<Personal>();
}
