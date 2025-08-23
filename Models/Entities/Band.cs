using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Band : IEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Detail { get; set; }

    public ulong? IsConfirm { get; set; }

    public string? Image { get; set; }

    public string? Extension { get; set; }

    public string? Headline { get; set; }

    public string? Url { get; set; }

    public int? RowNumber { get; set; }

    public string? Target { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }
}
