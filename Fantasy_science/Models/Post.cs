using System;
using System.Collections.Generic;

namespace Fantasy_science.Models;

public partial class Post
{
    public int IdPost { get; set; }

    public string PostName { get; set; } = null!;

    public decimal Salary { get; set; }

    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
