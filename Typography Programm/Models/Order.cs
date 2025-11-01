using System;
using System.Collections.Generic;

namespace Typography_Programm.Models;

public partial class Order
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public int? ClientId { get; set; }

    public int? EmployeeId { get; set; }

    public int? WorkTypeId { get; set; }

    public decimal? TotalCost { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateOnly? Deadline { get; set; }

    public DateOnly? ActualCompletionDate { get; set; }

    public virtual User? Client { get; set; }

    public virtual User? Employee { get; set; }

    public virtual ICollection<OrderResource> OrderResources { get; set; } = new List<OrderResource>();

    public virtual ICollection<OrderStatus> OrderStatuses { get; set; } = new List<OrderStatus>();

    public virtual WorkType? WorkType { get; set; }
}
