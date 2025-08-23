using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Newsletter
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public ulong? IsConfirm { get; set; }

    public string? Gsm { get; set; }
}
