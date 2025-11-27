using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace HomeWork_11_27_2025.Entity;

[Table("Group")]
public class Group : BaseEntity
{
    [Required]
    [MaxLength(30)]
    public string GroupNick { get; set; }
    [Required]
    public bool NeededMember { get;set; }
    [Required]
    [MaxLength(100)]
    public string TeamSlogan { get; set; }
    public DateOnly CreatedAt { get; set; }
    
    [JsonIgnore]
    public IEnumerable<Participant>? Participants { get; set; }
}