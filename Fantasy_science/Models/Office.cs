using System;
using System.Collections.Generic;

namespace Fantasy_science.Models;

public partial class Office
{
    public int IdOffice { get; set; }

    public string FullName { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public int? IdWorkerChief { get; set; }

    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    public virtual Worker? IdWorkerChiefNavigation { get; set; }

    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
