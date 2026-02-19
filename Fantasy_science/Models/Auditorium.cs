using System;
using System.Collections.Generic;

namespace Fantasy_science.Models;

public partial class Auditorium
{
    public int IdAuditorium { get; set; }

    public string AuditoriumName { get; set; } = null!;

    public string Floor { get; set; } = null!;

    public int? IdOffice { get; set; }

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual Office? IdOfficeNavigation { get; set; }
}
