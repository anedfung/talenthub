using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class OrgDepartmentSaveDto
{
    [Required]

    [StringLength(100)]

    public string DepartmentName { get; set; }

    [StringLength(200)]

    public string? DepartmentDescription { get; set; }
}
