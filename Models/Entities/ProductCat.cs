using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class ProductCat
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Detail { get; set; }

    public ulong? IsConfirm { get; set; }

    public string? Image { get; set; }

    public string? Extension { get; set; }

    public string? Headline { get; set; }

    public int? RowNumber { get; set; }

    public int CatId { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public virtual ProductCat Cat { get; set; } = null!;

    public virtual ICollection<ProductCat> InverseCat { get; set; } = new List<ProductCat>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
