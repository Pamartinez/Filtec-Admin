using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Filtec.Models.BaseItems;

public class BaseItem
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    // Initialised, so no entity needs to shadow it with `public new string Name = ""` for a non-null
    // default. Presentacion used to, and that shadow silently disabled its uniqueness check: inside
    // BaseService<T,H> where T : BaseItem, `item.Name` binds through the CONSTRAINT, so it read this
    // property while the modal and the handler wrote the derived one. Never shadow a BaseItem member.
    public virtual string Name { get; set; } = "";

    public DateTime CreateDateTime { get; set; }

    public DateTime UpdateDateTime { get; set; }
}