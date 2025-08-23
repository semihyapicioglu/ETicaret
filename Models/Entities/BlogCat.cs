using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class BlogCat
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

    public virtual ICollection<Blog> Blogs { get; set; } = new List<Blog>();

    public virtual BlogCat Cat { get; set; } = null!;

    public virtual ICollection<BlogCat> InverseCat { get; set; } = new List<BlogCat>();
}
