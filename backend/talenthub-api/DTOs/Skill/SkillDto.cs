using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class SkillDto
{
    public int Id { get; set; }

    [Required]

    [StringLength(100)]

    public string SkillName { get; set; }

    public int? SkillCategoryId { get; set; }

    [StringLength(200)]

    public string? SkillDescription { get; set; }
}
