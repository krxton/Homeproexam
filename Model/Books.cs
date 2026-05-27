using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("books")] 
public class Book
{
    [Key] 
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int id { get; set; }

    [Required]
    [MaxLength(200)]
    public string name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")] 
    public decimal price { get; set; }

}