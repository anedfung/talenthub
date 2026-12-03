using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class OrgDepartmentDto
{
    public int Id { get; set; }

    [Required]

    [StringLength(100)]

    public string DepartmentName { get; set; }

    [StringLength(200)]

    public string? DepartmentDescription { get; set; }
}
