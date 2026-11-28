using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Services;

namespace talenthub.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
	private readonly ICourseService _courseService;

	public CoursesController(ICourseService courseService)
	{
		_courseService = courseService;
	}

	[HttpGet]
	public async Task<ActionResult<List<CourseDto>>> GetAll()
	{
		return Ok(await _courseService.GetAllAsync());
	}

	[HttpGet("{id:int}")]
	public async Task<ActionResult<CourseDto>> GetById(int id)
	{
		var course = await _courseService.GetByIdAsync(id);

		if (course == null)
		{
			return NotFound();
		}

		return Ok(course);
	}

	[HttpPost]
	public async Task<ActionResult<CourseDto>> Create([FromBody] CourseSaveDto dto)
	{
		if (!ModelState.IsValid)
		{
			return ValidationProblem(ModelState);
		}

		var course = await _courseService.CreateAsync(dto);

		return CreatedAtAction(
			nameof(GetById),
			new { id = course.Id },
			course);
	}

	[HttpPut("{id:int}")]
	public async Task<ActionResult<CourseDto>> Update(
		int id,
		[FromBody] CourseSaveDto dto)
	{
		if (!ModelState.IsValid)
		{
			return ValidationProblem(ModelState);
		}

		var course = await _courseService.UpdateAsync(id, dto);

		if (course == null)
		{
			return NotFound();
		}

		return Ok(course);
	}

	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete(int id)
	{
		var deleted = await _courseService.DeleteAsync(id);

		if (!deleted)
		{
			return NotFound();
		}

		return NoContent();
	}
}