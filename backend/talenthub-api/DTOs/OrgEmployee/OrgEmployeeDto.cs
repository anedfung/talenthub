using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class OrgEmployeeDto
{
    public int Id { get; set; }

    [Required]

    [StringLength(25)]

    public string NationalId { get; set; }

    [Required]

    [StringLength(100)]

    public string FirstName { get; set; }

    [Required]

    [StringLength(100)]

    public string Surname { get; set; }

    [StringLength(200)]

    public string? Email { get; set; }

    [StringLength(20)]

    public string? Telephone { get; set; }

    public int? DepartmentId { get; set; }

    public int? JobId { get; set; }

    [Required]

    public DateTime EntryDate { get; set; }

    public bool? Active { get; set; }
}
