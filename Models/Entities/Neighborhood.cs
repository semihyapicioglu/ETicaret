using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Neighborhood
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Code { get; set; }

    public int? DistrictId { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
}
