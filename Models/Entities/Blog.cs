using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Blog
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

    public virtual ICollection<BlogFile> BlogFiles { get; set; } = new List<BlogFile>();

    public virtual ICollection<BlogImage> BlogImages { get; set; } = new List<BlogImage>();

    public virtual BlogCat Cat { get; set; } = null!;

    public virtual Editor? Editor { get; set; }
}
