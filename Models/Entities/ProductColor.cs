using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class ProductColor
{
    public int Id { get; set; }

    public string Color { get; set; } = null!;

    public ulong? IsConfirm { get; set; }

    public int? RowNumber { get; set; }

    public int ProductId { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Product Product { get; set; } = null!;
}
