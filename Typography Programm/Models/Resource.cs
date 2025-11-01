using System;
using System.Collections.Generic;

namespace Typography_Programm.Models;

public partial class Resource
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal? CurrentQuantity { get; set; }

    public decimal? MinQuantity { get; set; }

    public decimal? Cost { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public virtual ICollection<OrderResource> OrderResources { get; set; } = new List<OrderResource>();
}
