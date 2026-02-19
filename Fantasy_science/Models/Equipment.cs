using System;
using System.Collections.Generic;

namespace Fantasy_science.Models;

public partial class Equipment
{
    public int IdEquipment { get; set; }

    public string NameEquipment { get; set; } = null!;

    public int Weight { get; set; }

    public DateOnly BalanceDate { get; set; }

    public string InventoryNumber { get; set; } = null!;

    public string? Photo { get; set; }

    public int ServiceLife { get; set; }

    public string? Descriptoin { get; set; }

    public int? IdWorker { get; set; }

    public int? IdAuditorium { get; set; }

    public virtual Auditorium IdAuditoriumNavigation { get; set; } = null!;

    public virtual Worker? IdWorkerNavigation { get; set; }
}
