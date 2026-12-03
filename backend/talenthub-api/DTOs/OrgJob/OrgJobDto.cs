using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class OrgJobDto
{
    public int Id { get; set; }

    [Required]

    [StringLength(100)]

    public string JobName { get; set; }

    [StringLength(200)]

    public string? JobDescription { get; set; }
}
