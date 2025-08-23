using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class ProductImage
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Detail { get; set; }

    public ulong? IsConfirm { get; set; }

    public string? Image { get; set; }

    public string? Extension { get; set; }

    public string? Headline { get; set; }

    public int? RowNumber { get; set; }

    public int? TypeId { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public virtual Product? Type { get; set; }
}
