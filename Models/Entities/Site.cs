using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ETicaret.Models.Entities;

public partial class Site : IEntity
{
    public int SiteId { get; set; }

    public string Title { get; set; } = null!;

    public string? Url { get; set; }

    public string? Intro { get; set; }

    public string? Keywords { get; set; }

    public string? IntroImage { get; set; }

    public string? IntroExtension { get; set; }

    public string? LogoImage { get; set; }

    public string? LogoExtension { get; set; }

    public string? Shift { get; set; }

    public string Username { get; set; } = null!;

    [Required (ErrorMessage ="Boş geçilemez")]
    public string Password { get; set; } = null!;

    public string? AdminName { get; set; }

    public DateTime? LoginTime { get; set; }

    public string? AdminEmail { get; set; }

    public string? Smtpserver { get; set; }

    public string? Smtpuser { get; set; }

    public string? Smtppassword { get; set; }

    [Required (ErrorMessage ="Boş geçilemez")]
    [EmailAddress (ErrorMessage ="Geçerli bir e-mail adresi giriniz!")]
    public string? Email { get; set; }

    public string? Description { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Phone2 { get; set; }

    public string? Faks { get; set; }

    public string? City { get; set; }

    public string? District { get; set; }

    public string? Facebook { get; set; }

    public string? Twitter { get; set; }

    public string? Youtube { get; set; }

    public string? Instagram { get; set; }

    public string PaswordNew { get; set; } = null!;

    public string PasswordNewConfirm { get; set; } = null!;

    public string? Maps { get; set; }

    public string? ContactInfo { get; set; }

    public string? PopupImage { get; set; }

    public string? PopupExtension { get; set; }

    public string? Popup { get; set; }

    public string? Smtpport { get; set; }

    public ulong? Smtpssl { get; set; }

    public int? LogoWidth { get; set; }

    public int? LogoHeight { get; set; }

    public int? IntroWidth { get; set; }

    public int? IntroHeight { get; set; }

    public int? PopupWidth { get; set; }

    public int? PopupHeight { get; set; }

    public string? PopupUrl { get; set; }

    public string? PopupTarget { get; set; }

    public string? Error { get; set; }

    public string? CountryPhoneCode { get; set; }

    public string? Country { get; set; }
}
