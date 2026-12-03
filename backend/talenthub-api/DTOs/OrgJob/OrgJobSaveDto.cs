using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class OrgJobSaveDto
{
    [Required]

    [StringLength(100)]

    public string JobName { get; set; }

    [StringLength(200)]

    public string? JobDescription { get; set; }
}
