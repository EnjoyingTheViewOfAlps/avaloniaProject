using System;
using System.Collections.Generic;

namespace Typography_Programm.Models;

public partial class OrderResource
{
    public int Id { get; set; }

    public int? ResourceId { get; set; }

    public int? OrderId { get; set; }

    public decimal Quantity { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Resource? Resource { get; set; }
}
