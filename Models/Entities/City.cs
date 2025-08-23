using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class City
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Code { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual ICollection<District> Districts { get; set; } = new List<District>();
}
