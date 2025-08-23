using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Street
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int NeighborhoodId { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
}
