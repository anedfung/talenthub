using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class SkillSaveDto
{
    [Required]

    [StringLength(100)]

    public string SkillName { get; set; }

    public int? SkillCategoryId { get; set; }

    [StringLength(200)]

    public string? SkillDescription { get; set; }
}
