using System.ComponentModel.DataAnnotations.Schema;

namespace ETicaret.Models.Entities;

public partial class Slide : IEntity
{
 [NotMapped] // Column mapping EF tarafında zaten var, burada sadece interface için
    public int Id
    {
        get => SlideId;
        set => SlideId = value;
    }
}
