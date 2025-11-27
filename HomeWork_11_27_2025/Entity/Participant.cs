using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace HomeWork_11_27_2025.Entity;

[Table("Participant")]
public class Participant : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Fullname { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [MaxLength(12)]
    public string PhoneNumber { get; set; }
    [Required]
    [MaxLength(30)]
    public string Password { get; set; }
    public DateOnly CreatedAt { get; set; }
    
    [Required]
    public int GroupId { get; set; }
    public Group Group { get; set; }
}