using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Order
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public int? PaymentId { get; set; }

    public int? ShipperId { get; set; }

    public DateTime? OrderDate { get; set; }

    public ulong? IsPaid { get; set; }

    public ulong? IsComplated { get; set; }

    public int? AdressId { get; set; }

    public virtual Address? Adress { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Payment? Payment { get; set; }

    public virtual Shipper? Shipper { get; set; }
}
