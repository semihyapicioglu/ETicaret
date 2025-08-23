using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Product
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

    public int? EditorId { get; set; }

    public DateTime? Date { get; set; }

    public int? Views { get; set; }

    public int? Likes { get; set; }

    public float? Price { get; set; }

    public int BrandId { get; set; }

    public int? Discount { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual ProductCat Cat { get; set; } = null!;

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();

    public virtual ICollection<ProductFile> ProductFiles { get; set; } = new List<ProductFile>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
}
