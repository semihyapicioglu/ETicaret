using System;
using System.Collections.Generic;

namespace ETicaret.Models.Entities;

public partial class Customer : IEntity
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Detail { get; set; }

    public ulong? IsConfirm { get; set; }

    public string? Image { get; set; }

    public string? Extension { get; set; }

    public string? Headline { get; set; }

    public int? RowNumber { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public DateTime? Date { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? Linkedin { get; set; }

    public string? Facebook { get; set; }

    public string? Instagram { get; set; }

    public string? Twitter { get; set; }

    public string? Lastname { get; set; }

    public ulong? IsEmailView { get; set; }

    public ulong? IsLinkedinView { get; set; }

    public ulong? IsFacebookView { get; set; }

    public ulong? IsInstagramView { get; set; }

    public ulong? IsTwitterView { get; set; }

    public int? Views { get; set; }

    public int? Likes { get; set; }

    public string? PasswordNew { get; set; }

    public string? PasswordNewConfirm { get; set; }

    public ulong? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Code { get; set; }

    public ulong? IsAgreement { get; set; }

    public ulong? IsRemember { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual ICollection<Like> LikesNavigation { get; set; } = new List<Like>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
