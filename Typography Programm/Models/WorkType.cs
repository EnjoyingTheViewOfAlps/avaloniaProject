using System;
using System.Collections.Generic;

namespace Typography_Programm.Models;

public partial class WorkType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal? Price { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
