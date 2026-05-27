using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("users")] 
public class User
{
    [Key] 
    public int id { get; set; }

    public string username { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
    public string fullname { get; set; } = string.Empty;
}