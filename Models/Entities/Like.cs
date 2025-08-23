using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Like
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int ProductId { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}
