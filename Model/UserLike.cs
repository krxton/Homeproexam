using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApi;

[Table("user_likes")]
public class UserLike
{
    [Key]
    public int id { get; set; }

    [Required]
    public int user_id { get; set; }

    [Required]
    public int book_id { get; set; }
}