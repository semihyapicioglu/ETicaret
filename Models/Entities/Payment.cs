using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Payment
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public ulong? IsAllow { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
