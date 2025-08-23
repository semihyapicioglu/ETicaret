using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Message
{
    public int Id { get; set; }

    public string? Message1 { get; set; }

    public DateTime? Date { get; set; }

    public int? SenderId { get; set; }

    public ulong? IsRead { get; set; }

    public int? RecipientId { get; set; }

    public ulong? IsLike { get; set; }
}
