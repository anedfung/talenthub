using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class CourseDto
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string CourseName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? CourseDescription { get; set; }

    [Range(1, 10080)]
    public int DurationMinutes { get; set; }
}