using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Models;
using talenthub.Services;

namespace talenthub.Controllers;

[Route("api/courses")]
public class CourseController
    : GenericCrudController<Course, CourseDto, CourseSaveDto>
{
    public CourseController(
        IService<Course, CourseDto, CourseSaveDto> service)
        : base(service)
    {
    }
}