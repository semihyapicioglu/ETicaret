using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Shipper
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Url { get; set; }

    public float? Price { get; set; }

    public string? TrakingNumber { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
