using System.ComponentModel.DataAnnotations;

namespace HomeWork_11_27_2025.Entity;

public class BaseEntity
{
    [Key] public long Id { get; set; }
}