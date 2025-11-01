using System;
using System.Collections.Generic;

namespace Typography_Programm.Models;

public partial class Substatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrderStatus> OrderStatuses { get; set; } = new List<OrderStatus>();
}
